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
        
    Task AddAsync(
        User user,
        CancellationToken cancellationToken = default);

        Task<User?> GetByIdWithProfileAsync(int id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);     
}

