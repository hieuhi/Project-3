using EProject.Domain.Enums;

namespace EProject.Domain.Entities;

public class Query
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public QueryStatus Status { get; set; } = QueryStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public User User { get; set; } = null!;
    public ICollection<QueryResponse> Responses { get; set; } = new List<QueryResponse>();
}