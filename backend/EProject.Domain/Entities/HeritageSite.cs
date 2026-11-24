namespace EProject.Domain.Entities;

public class HeritageSite
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string HistoricalBackground { get; set; } = string.Empty;
    public string ArchitectureAndSignificance { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedByUserId { get; set; }
    public int? UpdatedByUserId { get; set; }

    public HeritageCategory Category { get; set; } = null!;
    public User? CreatedByUser { get; set; }
    public User? UpdatedByUser { get; set; }
    public ICollection<HeritageSiteImage> Images { get; set; } = new List<HeritageSiteImage>();
    public ICollection<EmailInvitation> Invitations { get; set; } = new List<EmailInvitation>();
}