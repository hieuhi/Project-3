using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Interactions;
using EProject.Domain.Entities;

namespace EProject.Application.Interactions;

public sealed class EmailInvitationService
{
    private readonly IEmailInvitationRepository _repo;
    private readonly IEmailService _emailService;

    public EmailInvitationService(IEmailInvitationRepository repo, IEmailService emailService)
    {
        _repo = repo;
        _emailService = emailService;
    }

    public async Task<(bool Success, string? Error)> SendInviteAsync(int userId, CreateEmailInvitationRequest? req, CancellationToken ct = default)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.RecipientEmail)) 
            return (false, "Recipient email is required.");

        var invitation = new EmailInvitation
        {
            HeritageSiteId = req.HeritageSiteId,
            SenderUserId = userId,
            RecipientEmail = req.RecipientEmail.Trim(),
            RecipientName = req.RecipientName?.Trim(),
            PersonalMessage = req.PersonalMessage?.Trim(),
            SentAt = DateTime.UtcNow,
            SentSuccessfully = false
        };

        try
        {
            var subject = "Lời mời khám phá di sản từ HeritageTrail";
            var body = $"<p>Xin chào {req.RecipientName ?? "bạn"},</p>" +
                       $"<p>Tôi vừa khám phá ra một địa điểm tuyệt vời trên HeritageTrail và nghĩ bạn sẽ thích nó!</p>" +
                       $"<p>Lời nhắn: {req.PersonalMessage ?? "Hãy cùng tôi khám phá nhé!"}</p>" +
                       $"<p>Trân trọng,<br/>Một người bạn.</p>";

            await _emailService.SendAsync(req.RecipientEmail.Trim(), subject, body, true, ct);
            invitation.SentSuccessfully = true;
        }
        catch (Exception ex)
        {
            invitation.ErrorMessage = ex.Message;
        }

        await _repo.AddAsync(invitation, ct);
        await _repo.SaveChangesAsync(ct);

        if (!invitation.SentSuccessfully) 
            return (false, "Failed to send email. Please try again later.");

        return (true, null);
    }
}