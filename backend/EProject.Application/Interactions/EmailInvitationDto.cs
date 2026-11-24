namespace EProject.Application.Interactions;
public sealed class CreateEmailInvitationRequest
{
    public int HeritageSiteId { get; set; }
    public string RecipientEmail { get; set; } = string.Empty;
    public string? RecipientName { get; set; }
    public string? PersonalMessage { get; set; }
}