namespace EProject.Domain.Entities;

public class QueryResponse
{
    public int Id { get; set; }
    public int QueryId { get; set; }
    public int AdminUserId { get; set; }
    public string ResponseText { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Query Query { get; set; } = null!;
    public User AdminUser { get; set; } = null!;
}