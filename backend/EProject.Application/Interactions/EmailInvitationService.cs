using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Interactions;
using EProject.Domain.Entities;
using System.Net;
using System.Net.Mail;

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

        var recipientEmail = req.RecipientEmail.Trim();
        try
        {
            var parsed = new MailAddress(recipientEmail);
            if (!string.Equals(parsed.Address, recipientEmail, StringComparison.OrdinalIgnoreCase))
                return (false, "Invalid recipient email format.");
        }
        catch
        {
            return (false, "Invalid recipient email format.");
        }

        var invitation = new EmailInvitation
        {
            HeritageSiteId = req.HeritageSiteId,
            SenderUserId = userId,
            RecipientEmail = recipientEmail,
            RecipientName = req.RecipientName?.Trim(),
            PersonalMessage = req.PersonalMessage?.Trim(),
            SentAt = DateTime.UtcNow,
            SentSuccessfully = false
        };

        try
        {
            var safeName = WebUtility.HtmlEncode(invitation.RecipientName ?? "friend");
            var safeMessage = WebUtility.HtmlEncode(invitation.PersonalMessage ?? "Come explore it with me!");

            var subject = "Invitation to explore heritage from HeritageTrail";
            var body = $"<p>Hello {safeName},</p>" +
                       $"<p>I just discovered a wonderful place on HeritageTrail and thought you would like it!</p>" +
                       $"<p>Message: {safeMessage}</p>" +
                       $"<p>Best regards,<br/>A friend.</p>";

            await _emailService.SendAsync(recipientEmail, subject, body, true, ct);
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