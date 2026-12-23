using EProject.Application.Members;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class MemberRepository : IMemberRepository
{
    private readonly AppDbContext _db;
    public MemberRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<User>> GetMembersAsync(CancellationToken ct = default)
    {
        return await _db.Users
            .Include(u => u.Profile)
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .Where(u => u.UserRoles.Any(ur => ur.Role.Name == "User"))
            .OrderByDescending(u => u.CreatedAt)
            .Take(500)
            .ToListAsync(ct);
    }

    public Task<User?> GetMemberByIdAsync(int id, CancellationToken ct = default)
    {
        return _db.Users
            .Include(u => u.UserRoles)
            .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(
                u => u.Id == id &&
                     u.UserRoles.Any(ur => ur.Role.Name == "User") &&
                     !u.UserRoles.Any(ur => ur.Role.Name == "Admin"),
                ct);
    }

    public async Task RevokeRefreshTokensAndSaveAsync(User user, bool revokeTokens, CancellationToken ct = default)
    {
        if (revokeTokens)
        {
            var now = DateTime.UtcNow;
            var activeTokens = await _db.RefreshTokens
                .Where(t => t.UserId == user.Id && t.RevokedAtUtc == null)
                .ToListAsync(ct);

            foreach (var token in activeTokens)
            {
                token.RevokedAtUtc = now;
            }
        }

        await _db.SaveChangesAsync(ct);
    }
}
