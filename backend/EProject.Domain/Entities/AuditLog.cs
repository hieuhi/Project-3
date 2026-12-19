namespace EProject.Domain.Entities;

public class AuditLog
{
    public int Id { get; set; }

    public int? AdminUserId { get; set; }

    public string AdminUsername { get; set; } = string.Empty;

    public string Action { get; set; } = string.Empty;

    public string Path { get; set; } = string.Empty;

    public int StatusCode { get; set; }

    public string? IpAddress { get; set; }

    public string? Details { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
