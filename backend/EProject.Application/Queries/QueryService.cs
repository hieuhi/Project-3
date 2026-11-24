using EProject.Application.Abstractions.Queries;
using EProject.Domain.Entities;
using EProject.Domain.Enums;

namespace EProject.Application.Queries;

public sealed class QueryService
{
    private readonly IQueryRepository _repo;

    public QueryService(IQueryRepository repo)
    {
        _repo = repo;
    }

    public async Task<IReadOnlyList<QueryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetAllAsync(ct);
        return items.Select(MapToDto).ToList();
    }

        public async Task<IReadOnlyList<QueryDto>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var items = await _repo.GetByUserIdAsync(userId, ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<(bool Success, string? Error, int? Id)> CreateAsync(int userId, CreateQueryRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.", null);
        if (string.IsNullOrWhiteSpace(req.Subject)) return (false, "Subject is required.", null);
        if (string.IsNullOrWhiteSpace(req.Message)) return (false, "Message is required.", null);

        var query = new Query
        {
            UserId = userId,
            Subject = req.Subject.Trim(),
            Message = req.Message.Trim(),
            Status = QueryStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(query, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, null, query.Id);
    }

    public async Task<(bool Success, string? Error)> ReplyAsync(int id, int adminId, ReplyQueryRequest? req, CancellationToken ct = default)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.ResponseText)) 
            return (false, "Response text is required.");

        var query = await _repo.GetByIdAsync(id, ct);
        if (query is null) return (false, "Query not found.");

        var response = new QueryResponse
        {
            QueryId = id,
            AdminUserId = adminId,
            ResponseText = req.ResponseText.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddResponseAsync(response, ct);
        
        query.Status = QueryStatus.Resolved;
        query.ResolvedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    private static QueryDto MapToDto(Query x) => new()
    {
        Id = x.Id,
        UserId = x.UserId,
        Username = x.User?.Username ?? "Unknown",
        Email = x.User?.Email ?? "Unknown",
        Subject = x.Subject,
        Message = x.Message,
        Status = (int)x.Status,
        CreatedAt = x.CreatedAt,
        Responses = x.Responses.Select(r => new QueryResponseDto
        {
            Id = r.Id,
            AdminName = r.AdminUser?.Username ?? "Admin",
            ResponseText = r.ResponseText,
            CreatedAt = r.CreatedAt
        }).ToList()
    };
}