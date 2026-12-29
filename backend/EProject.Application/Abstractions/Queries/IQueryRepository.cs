using EProject.Domain.Entities;

namespace EProject.Application.Abstractions.Queries;

public interface IQueryRepository
{
    Task<IReadOnlyList<Query>> GetAllAsync(CancellationToken ct = default);
    Task<Query?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Query>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<int> CountOpenByUserIdAsync(int userId, CancellationToken ct = default);
    Task<int> CountPendingAsync(CancellationToken ct = default);
    Task<bool> HasRecentDuplicateAsync(int userId, string message, DateTime sinceUtc, CancellationToken ct = default);
    Task AddAsync(Query query, CancellationToken ct = default);
    Task AddResponseAsync(QueryResponse response, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
