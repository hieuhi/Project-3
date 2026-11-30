using EProject.Application.Abstractions.Users;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using EProject.Application.Common;

namespace EProject.Infrastructure.Repositories;

public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<bool> ExistsByUsernameAsync(
        string username,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .AnyAsync(x => x.Username == username, cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .AnyAsync(x => x.Email == email, cancellationToken);
    }

    public Task<Role?> GetRoleByNameAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.Roles
            .FirstOrDefaultAsync(x => x.Name == roleName, cancellationToken);
    }

    public Task<User?> GetByUsernameAsync(
    string username,
    CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .Include(x => x.UserRoles)
            .ThenInclude(x => x.Role)
            .FirstOrDefaultAsync(
            x => x.Username == username,
            cancellationToken);
   }
   
        public Task<User?> GetByIdWithProfileAsync(int id, CancellationToken cancellationToken = default)
    {
        return _dbContext.Users
            .Include(x => x.Profile)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }
public async Task AddAsync(
        User user,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Users.AddAsync(user, cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
   {
    try
    {
        await _dbContext.SaveChangesAsync(cancellationToken);
    }
    catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
    {
        throw new DuplicateResourceException(
            "Username or email already exists.");
    }
    }

    private static bool IsUniqueConstraintViolation(DbUpdateException exception)
{
    return exception.InnerException?.Message.Contains(
               "duplicate",
               StringComparison.OrdinalIgnoreCase) == true
        || exception.InnerException?.Message.Contains(
               "unique",
               StringComparison.OrdinalIgnoreCase) == true
        || exception.InnerException?.Message.Contains(
               "2601",
               StringComparison.OrdinalIgnoreCase) == true
        || exception.InnerException?.Message.Contains(
               "2627",
               StringComparison.OrdinalIgnoreCase) == true;
}

}

