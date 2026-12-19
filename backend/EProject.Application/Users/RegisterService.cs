using EProject.Application.Abstractions.Security;
using EProject.Application.Abstractions.Users;
using EProject.Application.Common;
using EProject.Domain.Entities;

namespace EProject.Application.Users;

public sealed class RegisterService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public RegisterService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<(bool Success, string? Error, int? UserId)> RegisterAsync(
        RegisterRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return (false, "Registration request is required.", null);

        var username = (request.Username ?? string.Empty).Trim();
        var email = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        var password = request.Password ?? string.Empty;
        var fullName = (request.FullName ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(username))
            return (false, "Username is required.", null);

        if (username.Length < 3)
            return (false, "Username must be at least 3 characters.", null);

        if (username.Length > 50)
            return (false, "Username must not exceed 50 characters.", null);

        if (string.IsNullOrWhiteSpace(email))
            return (false, "Email is required.", null);

        try
        {
            var mailAddress = new System.Net.Mail.MailAddress(email);

            if (!string.Equals(
                    mailAddress.Address,
                    email,
                    StringComparison.OrdinalIgnoreCase))
            {
                return (false, "Invalid email format.", null);
            }
        }
        catch
        {
            return (false, "Invalid email format.", null);
        }

        if (string.IsNullOrWhiteSpace(password))
            return (false, "Password is required.", null);

        if (password.Length < 8)
            return (false, "Password must be at least 8 characters.", null);

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return (false, "Password must contain at least one letter and one number.", null);

        if (password.Length > 100)
            return (false, "Password must not exceed 100 characters.", null);

        if (string.IsNullOrWhiteSpace(fullName))
            return (false, "Full name is required.", null);

        if (fullName.Length > 150)
            return (false, "Full name must not exceed 150 characters.", null);

        if (await _userRepository.ExistsByUsernameAsync(username, cancellationToken))
            return (false, "Username is already in use.", null);

        if (await _userRepository.ExistsByEmailAsync(email, cancellationToken))
            return (false, "Email is already in use.", null);

        var role = await _userRepository.GetRoleByNameAsync("User", cancellationToken);

        if (role is null)
            return (false, "Default User role was not found.", null);

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = _passwordHasher.Hash(password),
            IsActive = true,
            EmailVerified = false,
            CreatedAt = DateTime.UtcNow
        };

        user.UserRoles.Add(new UserRole
        {
            User = user,
            RoleId = role.Id
        });

        user.Profile = new UserProfile
        {
            FullName = fullName,
            DateOfBirth = request.DateOfBirth,
            PhoneNumber = request.PhoneNumber?.Trim(),
            Occupation = request.Occupation?.Trim(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, cancellationToken);

        try
        {
            await _userRepository.SaveChangesAsync(cancellationToken);
        }
        catch (DuplicateResourceException)
        {
            return (false, "Username or email already exists.", null);
        }

        return (true, null, user.Id);
    }
}
