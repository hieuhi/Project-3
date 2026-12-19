using EProject.Application.Abstractions.Authentication;
using EProject.Application.Abstractions.Security;
using EProject.Application.Abstractions.Users;
using EProject.Domain.Entities;

namespace EProject.Application.Authentication;

public sealed class LoginService
{
    public const int MaxFailedAttempts = 5;
    public static readonly TimeSpan LockoutDuration = TimeSpan.FromMinutes(15);

    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenService _jwtTokenService;

    public LoginService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtTokenService jwtTokenService)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<(bool Success, string? Error, string? Token)> LoginAsync(
        LoginRequest? request,
        CancellationToken cancellationToken = default)
    {
        var result = await LoginWithUserAsync(request, cancellationToken);
        return (result.Success, result.Error, result.Token);
    }

    public async Task<(bool Success, string? Error, string? Token, User? User)> LoginWithUserAsync(
        LoginRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return (false, "Login request is required.", null, null);

        var username = request.Username.Trim();

        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username is required.", null, null);

        if (string.IsNullOrWhiteSpace(request.Password))
            return (false, "Password is required.", null, null);

        var user = await _userRepository.GetByUsernameAsync(
            username,
            cancellationToken);

        if (user is null)
            return (false, "Invalid username or password.", null, null);

        if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > DateTime.UtcNow)
            return (false, "Account is temporarily locked due to multiple failed login attempts. Please try again later.", null, null);

        // Verify password before checking IsActive to prevent account status enumeration
        var validPassword = _passwordHasher.Verify(
            request.Password,
            user.PasswordHash);

        if (!validPassword)
        {
            user.FailedLoginCount += 1;
            if (user.FailedLoginCount >= MaxFailedAttempts)
            {
                user.LockoutEndUtc = DateTime.UtcNow.Add(LockoutDuration);
                user.FailedLoginCount = 0;
            }
            await _userRepository.SaveChangesAsync(cancellationToken);
            return (false, "Invalid username or password.", null, null);
        }

        if (!user.IsActive)
            return (false, "Invalid username or password.", null, null);

        if (user.FailedLoginCount > 0 || user.LockoutEndUtc.HasValue)
        {
            user.FailedLoginCount = 0;
            user.LockoutEndUtc = null;
            await _userRepository.SaveChangesAsync(cancellationToken);
        }

        var token = _jwtTokenService.CreateToken(user);

        return (true, null, token, user);
    }
}