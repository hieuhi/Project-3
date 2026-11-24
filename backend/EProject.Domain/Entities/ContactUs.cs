namespace EProject.Domain.Entities;

public class ContactUs
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? MapEmbedUrl { get; set; }
    public string? Description { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public int? UpdatedByUserId { get; set; }

    public User? UpdatedByUser { get; set; }
}