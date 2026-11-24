namespace EProject.Domain.Entities;

public class GalleryImage
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? UploadedByUserId { get; set; }

    public User? UploadedByUser { get; set; }
}