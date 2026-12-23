using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.HeritageSites;
using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Users;
using EProject.Domain.Entities;

namespace EProject.Application.Interactions;

public sealed class EmailInvitationService
{
    private static readonly Regex UrlRegex = new(@"(https?://|www\.)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex ControlCharRegex = new(@"[\x00-\x08\x0B\x0C\x0E-\x1F]", RegexOptions.Compiled);

    private readonly IEmailInvitationRepository _repo;
    private readonly IEmailService _emailService;
    private readonly IHeritageSiteRepository _siteRepo;
    private readonly IUserRepository _userRepo;

    public EmailInvitationService(
        IEmailInvitationRepository repo,
        IEmailService emailService,
        IHeritageSiteRepository siteRepo,
        IUserRepository userRepo)
    {
        _repo = repo;
        _emailService = emailService;
        _siteRepo = siteRepo;
        _userRepo = userRepo;
    }

    public async Task<(bool Success, string? Error)> SendInviteAsync(int userId, CreateEmailInvitationRequest? req, CancellationToken ct = default)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.RecipientEmail))
            return (false, "Recipient email is required.");

        if (req.HeritageSiteId <= 0)
            return (false, "Invalid heritage site.");

        var sender = await _userRepo.GetByIdWithProfileAsync(userId, ct);
        if (sender is null || !sender.IsActive)
            return (false, "Account is not active.");
        if (!sender.EmailVerified)
            return (false, "Please verify your email address before sending invitations.");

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

        var recipientName = req.RecipientName?.Trim();
        var personalMessage = req.PersonalMessage?.Trim();

        if (recipientName is not null && recipientName.Length > 150)
            return (false, "Recipient name must not exceed 150 characters.");

        if (personalMessage is not null)
        {
            if (personalMessage.Length > 1000)
                return (false, "Personal message must not exceed 1000 characters.");
            if (UrlRegex.IsMatch(personalMessage) || ControlCharRegex.IsMatch(personalMessage))
                return (false, "Links and invalid characters are not allowed in personal messages.");
        }

        var site = await _siteRepo.GetByIdAsync(req.HeritageSiteId, includeImages: false, ct);
        if (site is null || !site.IsActive)
            return (false, "Heritage site not found.");

        var invitation = new EmailInvitation
        {
            HeritageSiteId = req.HeritageSiteId,
            SenderUserId = userId,
            RecipientEmail = recipientEmail,
            RecipientName = recipientName,
            PersonalMessage = personalMessage,
            SentAt = DateTime.UtcNow,
            SentSuccessfully = false
        };

        try
        {
            var safeName = WebUtility.HtmlEncode(invitation.RecipientName ?? "friend");
            var safeMessage = WebUtility.HtmlEncode(invitation.PersonalMessage ?? "Come explore it with me!");
            var safeSiteName = WebUtility.HtmlEncode(site.Name);

            var subject = $"Invitation to explore {site.Name} on HeritageTrail";
            var body = $"<p>Hello {safeName},</p>" +
                       $"<p>I just discovered <strong>{safeSiteName}</strong> on HeritageTrail and thought you would like it!</p>" +
                       $"<p>Message: {safeMessage}</p>" +
                       $"<p>Best regards,<br/>A friend.</p>";

            await _emailService.SendAsync(recipientEmail, subject, body, true, ct);
            invitation.SentSuccessfully = true;
        }
        catch (Exception ex)
        {
            invitation.ErrorMessage = ex.Message.Length > 500 ? ex.Message[..500] : ex.Message;
        }

        await _repo.AddAsync(invitation, ct);
        await _repo.SaveChangesAsync(ct);

        if (!invitation.SentSuccessfully)
            return (false, "Failed to send email. Please try again later.");

        return (true, null);
    }
}
