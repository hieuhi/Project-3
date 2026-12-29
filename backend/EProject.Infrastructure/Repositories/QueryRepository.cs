using EProject.Application.Abstractions.Queries;
using EProject.Domain.Entities;
using EProject.Domain.Enums;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class QueryRepository : IQueryRepository
{
    private readonly AppDbContext _db;
    public QueryRepository(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<Query>> GetAllAsync(CancellationToken ct = default)
        => await _db.Queries
            .Include(x => x.User)
            .Include(x => x.Responses).ThenInclude(r => r.AdminUser)
            .OrderByDescending(x => x.CreatedAt)
            .Take(500)
            .ToListAsync(ct);

    public Task<Query?> GetByIdAsync(int id, CancellationToken ct = default)
        => _db.Queries
            .Include(x => x.User)
            .Include(x => x.Responses)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Query>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        => await _db.Queries
            .Include(x => x.Responses).ThenInclude(r => r.AdminUser)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(500)
            .ToListAsync(ct);

    public Task<int> CountOpenByUserIdAsync(int userId, CancellationToken ct = default)
        => _db.Queries.CountAsync(
            x => x.UserId == userId &&
                 (x.Status == QueryStatus.Open || x.Status == QueryStatus.InProgress),
            ct);

    public Task<int> CountPendingAsync(CancellationToken ct = default)
        => _db.Queries.CountAsync(
            x => x.Status == QueryStatus.Open || x.Status == QueryStatus.InProgress,
            ct);

    public Task<bool> HasRecentDuplicateAsync(int userId, string message, DateTime sinceUtc, CancellationToken ct = default)
        => _db.Queries.AnyAsync(
            x => x.UserId == userId &&
                 x.CreatedAt >= sinceUtc &&
                 x.Message == message,
            ct);

    public async Task AddAsync(Query query, CancellationToken ct = default)
        => await _db.Queries.AddAsync(query, ct);

    public async Task AddResponseAsync(QueryResponse response, CancellationToken ct = default)
        => await _db.QueryResponses.AddAsync(response, ct);

    public Task SaveChangesAsync(CancellationToken ct = default)
        => _db.SaveChangesAsync(ct);
}
