namespace EProject.Application.Programmes;

public sealed class ProgrammeDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string FullDescription { get; set; } = string.Empty;
    public int ProgrammeType { get; set; }
    public string? Location { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int? MinAge { get; set; }
    public bool IsFree { get; set; }
    public int? MaxParticipants { get; set; }
}

public sealed class CreateProgrammeRequest
{
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string FullDescription { get; set; } = string.Empty;
    public int ProgrammeType { get; set; }
    public string? Location { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? CoverImageUrl { get; set; }
    public int? MinAge { get; set; }
    public bool IsFree { get; set; }
    public int? MaxParticipants { get; set; }
}

public sealed class UpdateProgrammeRequest
{
    public string Title { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string FullDescription { get; set; } = string.Empty;
    public int ProgrammeType { get; set; }
    public string? Location { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? CoverImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int? MinAge { get; set; }
    public bool IsFree { get; set; }
    public int? MaxParticipants { get; set; }
}
