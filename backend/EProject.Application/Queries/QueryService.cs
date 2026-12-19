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

        var subject = (req.Subject ?? string.Empty).Trim();
        var message = (req.Message ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(subject)) return (false, "Subject is required.", null);
        if (subject.Length < 3 || subject.Length > 200) return (false, "Subject must be between 3 and 200 characters.", null);

        if (string.IsNullOrWhiteSpace(message)) return (false, "Message is required.", null);
        if (message.Length < 10 || message.Length > 500) return (false, "Message must be between 10 and 500 characters.", null);

        var query = new Query
        {
            UserId = userId,
            Subject = subject,
            Message = message,
            Status = QueryStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(query, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, null, query.Id);
    }

    public async Task<(bool Success, string? Error)> ReplyAsync(int id, int adminId, ReplyQueryRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Response text is required.");

        var text = (req.ResponseText ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(text))
            return (false, "Response text is required.");
        if (text.Length > 2000)
            return (false, "Response text must not exceed 2000 characters.");

        var query = await _repo.GetByIdAsync(id, ct);
        if (query is null) return (false, "Query not found.");

        var response = new QueryResponse
        {
            QueryId = id,
            AdminUserId = adminId,
            ResponseText = text,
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