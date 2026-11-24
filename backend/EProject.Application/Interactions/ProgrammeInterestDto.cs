namespace EProject.Application.Interactions;

public sealed class ProgrammeInterestAdminDto
{
    public int Id { get; set; }
    public int ProgrammeId { get; set; }
    public string ProgrammeTitle { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string? Message { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
}

public sealed class CreateProgrammeInterestRequest
{
    public int ProgrammeId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Message { get; set; }
}

public sealed class UpdateInterestStatusRequest
{
    public int Status { get; set; } // 1 = Approved, 2 = Declined
}