namespace EProject.Domain.Entities;

public class OtherHeritageLocationImage
{
    public int Id { get; set; }
    public int OtherHeritageLocationId { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public bool IsPrimary { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public OtherHeritageLocation OtherHeritageLocation { get; set; } = null!;
}