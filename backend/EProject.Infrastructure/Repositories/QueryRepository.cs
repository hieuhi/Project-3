using EProject.Application.Abstractions.Queries;
using EProject.Domain.Entities;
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
            .ToListAsync(ct);

    public Task<Query?> GetByIdAsync(int id, CancellationToken ct = default)
        => _db.Queries
            .Include(x => x.Responses)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<IReadOnlyList<Query>> GetByUserIdAsync(int userId, CancellationToken ct = default)
        => await _db.Queries
            .Include(x => x.Responses).ThenInclude(r => r.AdminUser)
            .Where(x => x.UserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

    public async Task AddAsync(Query query, CancellationToken ct = default) 
        => await _db.Queries.AddAsync(query, ct);

    public async Task AddResponseAsync(QueryResponse response, CancellationToken ct = default) 
        => await _db.QueryResponses.AddAsync(response, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) 
        => _db.SaveChangesAsync(ct);
}