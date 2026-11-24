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
            .ToListAsync(ct);
    }
}