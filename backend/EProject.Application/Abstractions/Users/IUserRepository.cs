using EProject.Domain.Entities;

namespace EProject.Application.Abstractions.Users;

public interface IUserRepository
{
    Task<bool> ExistsByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<Role?> GetRoleByNameAsync(
        string roleName,
        CancellationToken cancellationToken = default);

    Task<User?> GetByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default);

    Task<User?> GetByEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdWithRolesAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<RefreshToken?> GetRefreshTokenByHashAsync(
        string tokenHash,
        CancellationToken cancellationToken = default);

    Task AddRefreshTokenAsync(
        RefreshToken token,
        CancellationToken cancellationToken = default);

    Task RevokeAllRefreshTokensAsync(
        int userId,
        CancellationToken cancellationToken = default);
        
    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default);

    Task<User?> GetByIdWithProfileAsync(int id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);     
}

