namespace EProject.Domain.Entities;

public class HeritageSiteImage
{
    public int Id { get; set; }
    public int HeritageSiteId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public HeritageSite HeritageSite { get; set; } = null!;
}