using System.Security.Claims;
using EProject.Application.Abstractions.Users;
using EProject.Application.Authentication;
using EProject.Application.Users;
using EProject.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace EProject.API.Controllers;

public sealed record RefreshTokenRequest(string? RefreshToken);
public sealed record ChangePasswordRequest(string CurrentPassword, string NewPassword);
public sealed record ForgotPasswordRequest(string Email);
public sealed record ResetPasswordRequest(string Email, string Token, string NewPassword);
public sealed record VerifyEmailRequest(string Email, string Token);

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    public const string AccessTokenCookieName = "ht_access_token";
    public const string RefreshTokenCookieName = "ht_refresh_token";

    private readonly RegisterService _registerService;
    private readonly LoginService _loginService;
    private readonly AccountSecurityService _accountSecurityService;
    private readonly IUserRepository _userRepository;
    private readonly IWebHostEnvironment _env;
    private readonly IConfiguration _configuration;

    public AuthController(
        RegisterService registerService,
        LoginService loginService,
        AccountSecurityService accountSecurityService,
        IUserRepository userRepository,
        IWebHostEnvironment env,
        IConfiguration configuration)
    {
        _registerService = registerService;
        _loginService = loginService;
        _accountSecurityService = accountSecurityService;
        _userRepository = userRepository;
        _env = env;
        _configuration = configuration;
    }

    [HttpPost("register")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registerService.RegisterAsync(
            request,
            cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        if (result.UserId.HasValue)
        {
            await _accountSecurityService.SendVerificationEmailByUserIdAsync(
                result.UserId.Value,
                cancellationToken);
        }

        return Ok(new
        {
            message = "Registration successful. Please check your email to verify your account.",
            userId = result.UserId
        });
    }

    [HttpPost("login")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _loginService.LoginWithUserAsync(
            request,
            cancellationToken);

        if (!result.Success || result.User is null || result.Token is null)
            return Unauthorized(new { message = result.Error });

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var refreshToken = await _accountSecurityService.IssueRefreshTokenAsync(
            result.User,
            ip,
            cancellationToken);

        SetAuthCookies(result.Token, refreshToken);

        var isMobile = string.Equals(Request.Headers["X-Client-Type"].ToString(), "mobile", StringComparison.OrdinalIgnoreCase);
        if (isMobile)
        {
            return Ok(new
            {
                message = "Login successful.",
                token = result.Token,
                refreshToken,
                user = ToUserDto(result.User)
            });
        }

        return Ok(new
        {
            message = "Login successful.",
            token = result.Token,
            user = ToUserDto(result.User)
        });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var user = await _userRepository.GetByIdWithRolesAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
            return Unauthorized();

        return Ok(ToUserDto(user));
    }

    [HttpPost("refresh")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Refresh(
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] RefreshTokenRequest? body,
        CancellationToken cancellationToken)
    {
        var rawRefreshToken = Request.Cookies[RefreshTokenCookieName];
        if (string.IsNullOrWhiteSpace(rawRefreshToken))
            rawRefreshToken = body?.RefreshToken;

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
        var result = await _accountSecurityService.RefreshAsync(rawRefreshToken, ip, cancellationToken);

        if (!result.Success || result.AccessToken is null || result.RefreshToken is null || result.User is null)
        {
            ClearAuthCookies();
            return Unauthorized(new { message = result.Error ?? "Session expired." });
        }

        SetAuthCookies(result.AccessToken, result.RefreshToken);

        var isMobile = string.Equals(Request.Headers["X-Client-Type"].ToString(), "mobile", StringComparison.OrdinalIgnoreCase);
        if (isMobile)
        {
            return Ok(new
            {
                message = "Token refreshed.",
                token = result.AccessToken,
                refreshToken = result.RefreshToken,
                user = ToUserDto(result.User)
            });
        }

        return Ok(new
        {
            message = "Token refreshed.",
            token = result.AccessToken,
            user = ToUserDto(result.User)
        });
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        int? userId = null;
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (int.TryParse(userIdStr, out var parsedId))
            userId = parsedId;

        var rawRefreshToken = Request.Cookies[RefreshTokenCookieName];
        await _accountSecurityService.LogoutAsync(userId, rawRefreshToken, cancellationToken);

        ClearAuthCookies();
        return Ok(new { message = "Logged out successfully." });
    }

    [HttpPost("change-password")]
    [Authorize]
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> ChangePassword(
        [FromBody] ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized();

        var result = await _accountSecurityService.ChangePasswordAsync(
            userId,
            request.CurrentPassword,
            request.NewPassword,
            cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        ClearAuthCookies();
        return Ok(new { message = "Password changed successfully. Please sign in again." });
    }

    [HttpPost("forgot-password")]
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> ForgotPassword(
        [FromBody] ForgotPasswordRequest request,
        CancellationToken cancellationToken)
    {
        await _accountSecurityService.ForgotPasswordAsync(request.Email, cancellationToken);
        return Ok(new
        {
            message = "If an account with that email exists, a password reset link has been sent."
        });
    }

    [HttpPost("reset-password")]
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> ResetPassword(
        [FromBody] ResetPasswordRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _accountSecurityService.ResetPasswordAsync(
            request.Email,
            request.Token,
            request.NewPassword,
            cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        ClearAuthCookies();
        return Ok(new { message = "Password has been reset successfully. You can now sign in." });
    }

    [HttpPost("verify-email")]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> VerifyEmail(
        [FromBody] VerifyEmailRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _accountSecurityService.VerifyEmailAsync(
            request.Email,
            request.Token,
            cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new { message = "Email verified successfully." });
    }

    [HttpPost("resend-verification")]
    [Authorize]
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> ResendVerification(CancellationToken cancellationToken)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId))
            return Unauthorized();

        await _accountSecurityService.SendVerificationEmailByUserIdAsync(userId, cancellationToken);
        return Ok(new { message = "Verification email has been sent if your account is not yet verified." });
    }

    private void SetAuthCookies(string accessToken, string refreshToken)
    {
        var expiresMinutes =
            int.TryParse(_configuration["Jwt:ExpiresMinutes"], out var minutes)
                ? minutes
                : 60;

        var isProd = !_env.IsDevelopment();
        var sameSite = isProd ? SameSiteMode.None : SameSiteMode.Lax;

        Response.Cookies.Append(AccessTokenCookieName, accessToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = isProd,
            SameSite = sameSite,
            Path = "/",
            Expires = DateTimeOffset.UtcNow.AddMinutes(expiresMinutes)
        });

        Response.Cookies.Append(RefreshTokenCookieName, refreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = isProd,
            SameSite = sameSite,
            Path = "/api/Auth",
            Expires = DateTimeOffset.UtcNow.Add(AccountSecurityService.RefreshTokenLifetime)
        });
    }

    private void ClearAuthCookies()
    {
        var isProd = !_env.IsDevelopment();
        var sameSite = isProd ? SameSiteMode.None : SameSiteMode.Lax;

        Response.Cookies.Delete(AccessTokenCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = isProd,
            SameSite = sameSite,
            Path = "/"
        });

        Response.Cookies.Delete(RefreshTokenCookieName, new CookieOptions
        {
            HttpOnly = true,
            Secure = isProd,
            SameSite = sameSite,
            Path = "/api/Auth"
        });
    }

    private static object ToUserDto(User user)
    {
        var role = user.UserRoles
            .Select(ur => ur.Role?.Name)
            .FirstOrDefault(r => !string.IsNullOrWhiteSpace(r)) ?? "User";

        return new
        {
            userId = user.Id,
            username = user.Username,
            email = user.Email,
            role,
            emailVerified = user.EmailVerified
        };
    }
}
