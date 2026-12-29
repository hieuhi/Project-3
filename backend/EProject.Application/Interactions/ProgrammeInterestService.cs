using System.Collections.Concurrent;
using System.Net;
using System.Text.RegularExpressions;
using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Notifications;
using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Users;
using EProject.Application.Authentication;
using EProject.Application.Common;
using EProject.Domain.Entities;
using EProject.Domain.Enums;

namespace EProject.Application.Interactions;

public sealed class ProgrammeInterestService
{
    private static readonly ConcurrentDictionary<int, SemaphoreSlim> ProgrammeLocks = new();
    private static readonly Regex PhoneRegex = new(@"^[0-9+\-\s()]{8,20}$", RegexOptions.Compiled);
    private static readonly Regex UrlRegex = new(@"(https?://|www\.)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex ControlCharRegex = new(@"[\x00-\x08\x0B\x0C\x0E-\x1F]", RegexOptions.Compiled);

    private readonly IProgrammeInterestRepository _repo;
    private readonly IProgrammeRepository _programmeRepo;
    private readonly IUserRepository _userRepo;
    private readonly IUserNotificationRepository? _notificationRepo;
    private readonly IEmailService? _emailService;
    private readonly AccountSecurityOptions? _securityOptions;

    public ProgrammeInterestService(
        IProgrammeInterestRepository repo,
        IProgrammeRepository programmeRepo,
        IUserRepository userRepo,
        IUserNotificationRepository? notificationRepo = null,
        IEmailService? emailService = null,
        AccountSecurityOptions? securityOptions = null)
    {
        _repo = repo;
        _programmeRepo = programmeRepo;
        _userRepo = userRepo;
        _notificationRepo = notificationRepo;
        _emailService = emailService;
        _securityOptions = securityOptions;
    }

    public async Task<(bool Success, string? Error)> RegisterAsync(int userId, CreateProgrammeInterestRequest? req, CancellationToken ct = default)
    {
        if (req is null || req.ProgrammeId <= 0) return (false, "Invalid request.");

        var programme = await _programmeRepo.GetByIdAsync(req.ProgrammeId, ct);
        if (programme is null) return (false, "Programme does not exist.");
        if (!programme.IsActive) return (false, "This programme is not available for registration.");

        var user = await _userRepo.GetByIdWithProfileAsync(userId, ct);
        if (user is null || !user.IsActive)
            return (false, "Account is not active.");
        if (!user.EmailVerified)
            return (false, "Please verify your email address before registering for an event.");

        var phone = (req.PhoneNumber ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(phone) || !PhoneRegex.IsMatch(phone))
            return (false, "A valid phone number (8–20 characters) is required.");

        var msg = string.IsNullOrWhiteSpace(req.Message) ? null : req.Message.Trim();
        if (msg is not null)
        {
            if (msg.Length > 1000)
                return (false, "Message must not exceed 1000 characters.");
            if (UrlRegex.IsMatch(msg) || ControlCharRegex.IsMatch(msg))
                return (false, "Links and invalid characters are not allowed in the message.");
        }

        // Check programme schedule
        var today = DateTime.UtcNow;
        if (programme.StartDate < today)
        {
            return (false, "This programme has already started or ended and cannot be registered for.");
        }
        if (programme.EndDate.HasValue && programme.EndDate.Value < today)
        {
            return (false, "This programme has already ended and cannot be registered for.");
        }

        // 3. Check age requirement (outside lock)
        if (programme.MinAge.HasValue)
        {
            if (user.Profile?.DateOfBirth == null)
                return (false, "Please update your date of birth in your profile to register for this programme.");

            var age = DateTime.Today.Year - user.Profile.DateOfBirth.Value.Year;
            if (user.Profile.DateOfBirth.Value.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < programme.MinAge.Value)
                return (false, $"You must be at least {programme.MinAge.Value} years old to join this programme.");
        }

        // Serialize duplicate & capacity check + insert per programme to prevent overselling MaxParticipants
        var gate = ProgrammeLocks.GetOrAdd(req.ProgrammeId, _ => new SemaphoreSlim(1, 1));
        await gate.WaitAsync(ct);
        try
        {
            // 1. Check duplicate registration
            if (await _repo.ExistsAsync(req.ProgrammeId, userId, ct))
                return (false, "You have already registered for this programme.");

            // 2. Check participant limit
            if (programme.MaxParticipants.HasValue)
            {
                var currentApprovedCount = await _repo.CountApprovedByProgrammeIdAsync(req.ProgrammeId, ct);
                if (currentApprovedCount >= programme.MaxParticipants.Value)
                    return (false, "The programme has reached its maximum number of participants.");
            }

            // 4. Create registration and auto-approve (Approved)
            var interest = new ProgrammeInterest
            {
                ProgrammeId = req.ProgrammeId,
                UserId = userId,
                PhoneNumber = phone,
                Message = msg,
                Status = ProgrammeInterestStatus.Approved,
                CreatedAt = DateTime.UtcNow,
                ProcessedAt = DateTime.UtcNow
            };

            await _repo.AddAsync(interest, ct);
            try
            {
                await _repo.SaveChangesAsync(ct);
            }
            catch (DuplicateResourceException)
            {
                return (false, "You have already registered for this programme.");
            }
        }
        finally
        {
            gate.Release();
        }

        // Send in-app notification & confirmation email OUTSIDE the SemaphoreSlim lock
        var dateText = programme.StartDate.ToString("dd MMM yyyy");
        var locationText = string.IsNullOrWhiteSpace(programme.Location) ? string.Empty : $" at {programme.Location}";
        var linkUrl = string.IsNullOrWhiteSpace(programme.Slug) ? "/profile" : $"/events/{programme.Slug}";

        if (_notificationRepo is not null)
        {
            var notification = new UserNotification
            {
                UserId = userId,
                Type = "EventRegistration",
                Title = $"Event Registration Confirmed: {programme.Title}",
                Message = $"You are registered for {programme.Title} on {dateText}{locationText}.",
                LinkUrl = linkUrl,
                IsRead = false,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _notificationRepo.AddAsync(notification, ct);
            await _notificationRepo.SaveChangesAsync(ct);
        }

        if (_emailService is not null && !string.IsNullOrWhiteSpace(user.Email))
        {
            var clientUrl = (_securityOptions?.ClientBaseUrl ?? "http://localhost:5173").TrimEnd('/');
            var eventUrl = $"{clientUrl}{linkUrl}";
            var safeUser = WebUtility.HtmlEncode(user.Username ?? "there");
            var safeTitle = WebUtility.HtmlEncode(programme.Title);
            var safeDate = WebUtility.HtmlEncode(dateText);
            var safeLocation = WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(programme.Location) ? "TBA" : programme.Location);
            var safePhone = WebUtility.HtmlEncode(phone);
            var feeNote = programme.IsFree ? "Free Entry" : "Paid Event (see details on page)";
            var safeUrl = WebUtility.HtmlEncode(eventUrl);

            var htmlBody = $"""
                <div style="font-family: Arial, sans-serif; color: #1e293b; max-width: 600px; margin: 0 auto; border: 1px solid #e2e8f0; border-radius: 8px; padding: 24px;">
                    <h2 style="color: #9b3c2d; margin-top: 0;">HeritageTrail — Event Registration Confirmed</h2>
                    <p>Hello <strong>{safeUser}</strong>,</p>
                    <p>Your registration for <strong>{safeTitle}</strong> has been confirmed.</p>
                    <div style="background: #faf8f4; border-left: 4px solid #9b3c2d; padding: 12px 16px; margin: 16px 0;">
                        <p style="margin: 4px 0;"><strong>Date:</strong> {safeDate}</p>
                        <p style="margin: 4px 0;"><strong>Location:</strong> {safeLocation}</p>
                        <p style="margin: 4px 0;"><strong>Admission:</strong> {feeNote}</p>
                        <p style="margin: 4px 0;"><strong>Contact Phone:</strong> {safePhone}</p>
                    </div>
                    <p style="margin-top: 20px;">
                        <a href="{safeUrl}" style="display: inline-block; background: #9b3c2d; color: #ffffff; text-decoration: none; padding: 10px 18px; border-radius: 4px;">View Event Details</a>
                    </p>
                    <p style="font-size: 12px; color: #64748b; margin-top: 24px;">We look forward to seeing you at HeritageTrail!</p>
                </div>
                """;

            try
            {
                await _emailService.SendAsync(
                    user.Email,
                    $"HeritageTrail: Registration confirmed for \"{programme.Title}\"",
                    htmlBody,
                    isHtml: true,
                    ct);
            }
            catch
            {
                // Email delivery failure must not fail event registration
            }
        }

        return (true, null);
    }

    public async Task<IReadOnlyList<ProgrammeInterestAdminDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetAllWithDetailsAsync(ct);
        return items.Select(x => new ProgrammeInterestAdminDto
        {
            Id = x.Id,
            ProgrammeId = x.ProgrammeId,
            ProgrammeTitle = x.Programme?.Title ?? "Unknown",
            Username = x.User?.Username ?? "Unknown",
            Email = x.User?.Email ?? "Unknown",
            PhoneNumber = x.PhoneNumber,
            Message = x.Message,
            Status = (int)x.Status,
            CreatedAt = x.CreatedAt
        }).ToList();
    }

    public async Task<IReadOnlyList<ProgrammeInterestAdminDto>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var items = await _repo.GetByUserIdAsync(userId, ct);
        return items.Select(x => new ProgrammeInterestAdminDto
        {
            Id = x.Id,
            ProgrammeId = x.ProgrammeId,
            ProgrammeTitle = x.Programme?.Title ?? "Unknown",
            Username = x.User?.Username ?? "Unknown",
            Email = x.User?.Email ?? "Unknown",
            PhoneNumber = x.PhoneNumber,
            Message = x.Message,
            Status = (int)x.Status,
            CreatedAt = x.CreatedAt
        }).ToList();
    }

    public async Task<(bool Success, string? Error)> UpdateStatusAsync(int id, UpdateInterestStatusRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.");
        var interest = await _repo.GetByIdAsync(id, ct);
        if (interest is null) return (false, "Not found.");
        interest.Status = (ProgrammeInterestStatus)req.Status;
        interest.ProcessedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }
}
