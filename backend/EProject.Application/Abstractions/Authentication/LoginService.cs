using EProject.Application.Abstractions.Authentication;
using EProject.Application.Abstractions.Security;
using EProject.Application.Abstractions.Users;

namespace EProject.Application.Authentication;

public sealed class LoginService
{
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
        if (request is null)
            return (false, "Login request is required.", null);

        var username = request.Username.Trim();

        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username is required.", null);

        if (string.IsNullOrWhiteSpace(request.Password))
            return (false, "Password is required.", null);

        var user = await _userRepository.GetByUsernameAsync(
            username,
            cancellationToken);

        if (user is null)
            return (false, "Invalid username or password.", null);

        if (!user.IsActive)
            return (false, "User account is inactive.", null);

        var validPassword = _passwordHasher.Verify(
            request.Password,
            user.PasswordHash);

        if (!validPassword)
            return (false, "Invalid username or password.", null);

        var token = _jwtTokenService.CreateToken(user);

        return (true, null, token);
    }
}