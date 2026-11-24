namespace EProject.Domain.Entities;

public class EmailInvitation
{
    public int Id { get; set; }
    public int HeritageSiteId { get; set; }
    public int SenderUserId { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public string? RecipientName { get; set; }
    public string? PersonalMessage { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool SentSuccessfully { get; set; }
    public string? ErrorMessage { get; set; }

    public HeritageSite HeritageSite { get; set; } = null!;
    public User SenderUser { get; set; } = null!;
}