using EProject.Domain.Enums;

namespace EProject.Domain.Entities;

public class ProgrammeInterest
{
    public int Id { get; set; }
    public int ProgrammeId { get; set; }
    public int UserId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Message { get; set; }
    public ProgrammeInterestStatus Status { get; set; } = ProgrammeInterestStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
    public int? ProcessedByUserId { get; set; }

    public Programme Programme { get; set; } = null!;
    public User User { get; set; } = null!;
    public User? ProcessedByUser { get; set; }
}