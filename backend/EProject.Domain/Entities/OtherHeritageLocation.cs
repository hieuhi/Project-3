namespace EProject.Domain.Entities;

public class OtherHeritageLocation
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedByUserId { get; set; }

    public User? CreatedByUser { get; set; }
    public ICollection<OtherHeritageLocationImage> Images { get; set; } = new List<OtherHeritageLocationImage>();
}