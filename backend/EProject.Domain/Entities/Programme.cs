using EProject.Domain.Enums;

namespace EProject.Domain.Entities;

public class Programme
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string FullDescription { get; set; } = string.Empty;
    public ProgrammeType ProgrammeType { get; set; }
    public string? Location { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? CoverImageUrl { get; set; }

    public int? MinAge { get; set; }
    public bool IsFree { get; set; } = true;
    public int? MaxParticipants { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public int? CreatedByUserId { get; set; }

    public User? CreatedByUser { get; set; }
    public ICollection<ProgrammeInterest> Interests { get; set; } = new List<ProgrammeInterest>();
}
