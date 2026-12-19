using System.Net;
using System.Security.Cryptography;
using System.Text;
using EProject.Application.Abstractions.Authentication;
using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Security;
using EProject.Application.Abstractions.Users;
using EProject.Domain.Entities;

namespace EProject.Application.Authentication;

public sealed record AccountSecurityOptions(string ClientBaseUrl = "http://localhost:5173");

public sealed class AccountSecurityService
{
    public static readonly TimeSpan RefreshTokenLifetime = TimeSpan.FromDays(7);
    public static readonly TimeSpan PasswordResetLifetime = TimeSpan.FromMinutes(30);
    public static readonly TimeSpan EmailVerificationLifetime = TimeSpan.FromHours(24);

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IEmailService _emailService;
    private readonly string _clientUrl;

    public AccountSecurityService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService,
        IEmailService emailService,
        AccountSecurityOptions? options = null)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
        _emailService = emailService;
        _clientUrl = (options?.ClientBaseUrl ?? "http://localhost:5173").TrimEnd('/');
    }

    public async Task<string> IssueRefreshTokenAsync(
        User user,
        string? ipAddress,
        CancellationToken ct = default)
    {
        var rawToken = _jwtTokenService.GenerateSecureToken();
        var tokenHash = _jwtTokenService.HashToken(rawToken);

        var entity = new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.Add(RefreshTokenLifetime),
            CreatedByIp = ipAddress
        };

        await _userRepository.AddRefreshTokenAsync(entity, ct);
        await _userRepository.SaveChangesAsync(ct);

        return rawToken;
    }

    public async Task<(bool Success, string? Error, string? AccessToken, string? RefreshToken, User? User)> RefreshAsync(
        string? rawRefreshToken,
        string? ipAddress,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
            return (false, "Refresh token is required.", null, null, null);

        var tokenHash = _jwtTokenService.HashToken(rawRefreshToken);
        var existing = await _userRepository.GetRefreshTokenByHashAsync(tokenHash, ct);

        if (existing is null || existing.RevokedAtUtc.HasValue || existing.ExpiresAtUtc <= DateTime.UtcNow)
            return (false, "Invalid or expired refresh token.", null, null, null);

        if (existing.User is null || !existing.User.IsActive)
            return (false, "Invalid or expired refresh token.", null, null, null);

        var newRawRefreshToken = _jwtTokenService.GenerateSecureToken();
        var newHash = _jwtTokenService.HashToken(newRawRefreshToken);

        existing.RevokedAtUtc = DateTime.UtcNow;
        existing.ReplacedByTokenHash = newHash;

        await _userRepository.AddRefreshTokenAsync(new RefreshToken
        {
            UserId = existing.UserId,
            TokenHash = newHash,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.Add(RefreshTokenLifetime),
            CreatedByIp = ipAddress
        }, ct);

        await _userRepository.SaveChangesAsync(ct);

        var accessToken = _jwtTokenService.CreateToken(existing.User);
        return (true, null, accessToken, newRawRefreshToken, existing.User);
    }

    public async Task LogoutAsync(
        int? userId,
        string? rawRefreshToken,
        CancellationToken ct = default)
    {
        var changed = false;

        if (!string.IsNullOrWhiteSpace(rawRefreshToken))
        {
            var tokenHash = _jwtTokenService.HashToken(rawRefreshToken);
            var existing = await _userRepository.GetRefreshTokenByHashAsync(tokenHash, ct);
            if (existing is not null && !existing.RevokedAtUtc.HasValue)
            {
                existing.RevokedAtUtc = DateTime.UtcNow;
                changed = true;
            }
        }

        if (userId.HasValue)
        {
            var user = await _userRepository.GetByIdWithRolesAsync(userId.Value, ct);
            if (user is not null)
            {
                user.TokenVersion += 1;
                changed = true;
            }
            await _userRepository.RevokeAllRefreshTokensAsync(userId.Value, ct);
            changed = true;
        }

        if (changed)
        {
            await _userRepository.SaveChangesAsync(ct);
        }
    }

    public async Task<(bool Success, string? Error)> ChangePasswordAsync(
        int userId,
        string? currentPassword,
        string? newPassword,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(currentPassword))
            return (false, "Current password is required.");

        var passwordError = ValidatePassword(newPassword);
        if (passwordError is not null)
            return (false, passwordError);

        var user = await _userRepository.GetByIdWithRolesAsync(userId, ct);
        if (user is null || !user.IsActive)
            return (false, "Account not found.");

        if (!_passwordHasher.Verify(currentPassword, user.PasswordHash))
            return (false, "Current password is incorrect.");

        user.PasswordHash = _passwordHasher.Hash(newPassword!);
        user.TokenVersion += 1;
        await _userRepository.RevokeAllRefreshTokensAsync(user.Id, ct);
        await _userRepository.SaveChangesAsync(ct);

        return (true, null);
    }

    public async Task ForgotPasswordAsync(string? email, CancellationToken ct = default)
    {
        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalized))
            return;

        var user = await _userRepository.GetByEmailAsync(normalized, ct);
        if (user is null || !user.IsActive)
            return;

        var rawToken = _jwtTokenService.GenerateSecureToken();
        user.PasswordResetTokenHash = _jwtTokenService.HashToken(rawToken);
        user.PasswordResetExpiresUtc = DateTime.UtcNow.Add(PasswordResetLifetime);
        await _userRepository.SaveChangesAsync(ct);

        var resetUrl = $"{_clientUrl}/reset-password?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(rawToken)}";
        var encodedName = WebUtility.HtmlEncode(user.Username);
        var encodedUrl = WebUtility.HtmlEncode(resetUrl);

        var htmlBody = $"""
            <p>Hello {encodedName},</p>
            <p>We received a request to reset your HeritageTrail password. Click the link below to choose a new password (valid for 30 minutes):</p>
            <p><a href="{encodedUrl}">Reset your password</a></p>
            <p>If you did not request this, you can safely ignore this email.</p>
            """;

        try
        {
            await _emailService.SendAsync(user.Email, "Reset your HeritageTrail password", htmlBody, isHtml: true, cancellationToken: ct);
        }
        catch
        {
            // Do not leak email delivery state to caller
        }
    }

    public async Task<(bool Success, string? Error)> ResetPasswordAsync(
        string? email,
        string? token,
        string? newPassword,
        CancellationToken ct = default)
    {
        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalized) || string.IsNullOrWhiteSpace(token))
            return (false, "Invalid or expired reset link.");

        var passwordError = ValidatePassword(newPassword);
        if (passwordError is not null)
            return (false, passwordError);

        var user = await _userRepository.GetByEmailAsync(normalized, ct);
        if (user is null ||
            !user.IsActive ||
            string.IsNullOrWhiteSpace(user.PasswordResetTokenHash) ||
            !user.PasswordResetExpiresUtc.HasValue ||
            user.PasswordResetExpiresUtc.Value <= DateTime.UtcNow)
        {
            return (false, "Invalid or expired reset link.");
        }

        var providedHash = _jwtTokenService.HashToken(token);
        if (!FixedTimeEqualsHex(user.PasswordResetTokenHash, providedHash))
            return (false, "Invalid or expired reset link.");

        user.PasswordHash = _passwordHasher.Hash(newPassword!);
        user.PasswordResetTokenHash = null;
        user.PasswordResetExpiresUtc = null;
        user.FailedLoginCount = 0;
        user.LockoutEndUtc = null;
        user.TokenVersion += 1;

        await _userRepository.RevokeAllRefreshTokensAsync(user.Id, ct);
        await _userRepository.SaveChangesAsync(ct);

        return (true, null);
    }

    public async Task SendVerificationEmailByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdWithRolesAsync(userId, ct);
        if (user is null || user.EmailVerified)
            return;

        await SendVerificationEmailAsync(user, ct);
    }

    public async Task SendVerificationEmailAsync(User user, CancellationToken ct = default)
    {
        var rawToken = _jwtTokenService.GenerateSecureToken();
        user.EmailVerificationTokenHash = _jwtTokenService.HashToken(rawToken);
        user.EmailVerificationExpiresUtc = DateTime.UtcNow.Add(EmailVerificationLifetime);
        await _userRepository.SaveChangesAsync(ct);

        var verifyUrl = $"{_clientUrl}/verify-email?email={Uri.EscapeDataString(user.Email)}&token={Uri.EscapeDataString(rawToken)}";
        var encodedName = WebUtility.HtmlEncode(user.Username);
        var encodedUrl = WebUtility.HtmlEncode(verifyUrl);

        var htmlBody = $"""
            <p>Welcome to HeritageTrail, {encodedName}!</p>
            <p>Please verify your email address by clicking the link below (valid for 24 hours):</p>
            <p><a href="{encodedUrl}">Verify your email address</a></p>
            """;

        try
        {
            await _emailService.SendAsync(user.Email, "Verify your HeritageTrail email", htmlBody, isHtml: true, cancellationToken: ct);
        }
        catch
        {
            // Best-effort delivery; user can request resend
        }
    }

    public async Task<(bool Success, string? Error)> VerifyEmailAsync(
        string? email,
        string? token,
        CancellationToken ct = default)
    {
        var normalized = (email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalized) || string.IsNullOrWhiteSpace(token))
            return (false, "Invalid or expired verification link.");

        var user = await _userRepository.GetByEmailAsync(normalized, ct);
        if (user is null)
            return (false, "Invalid or expired verification link.");

        if (user.EmailVerified)
            return (true, null);

        if (string.IsNullOrWhiteSpace(user.EmailVerificationTokenHash) ||
            !user.EmailVerificationExpiresUtc.HasValue ||
            user.EmailVerificationExpiresUtc.Value <= DateTime.UtcNow)
        {
            return (false, "Invalid or expired verification link.");
        }

        var providedHash = _jwtTokenService.HashToken(token);
        if (!FixedTimeEqualsHex(user.EmailVerificationTokenHash, providedHash))
            return (false, "Invalid or expired verification link.");

        user.EmailVerified = true;
        user.EmailVerificationTokenHash = null;
        user.EmailVerificationExpiresUtc = null;
        await _userRepository.SaveChangesAsync(ct);

        return (true, null);
    }

    public static string? ValidatePassword(string? password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return "Password is required.";
        if (password.Length < 8)
            return "Password must be at least 8 characters.";
        if (password.Length > 100)
            return "Password must not exceed 100 characters.";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return "Password must contain at least one letter and one number.";
        return null;
    }

    private static bool FixedTimeEqualsHex(string a, string b)
    {
        var bytesA = Encoding.UTF8.GetBytes(a);
        var bytesB = Encoding.UTF8.GetBytes(b);
        return CryptographicOperations.FixedTimeEquals(bytesA, bytesB);
    }
}
