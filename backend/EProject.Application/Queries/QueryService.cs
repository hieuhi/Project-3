using System.Net;
using System.Text.RegularExpressions;
using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Notifications;
using EProject.Application.Abstractions.Queries;
using EProject.Application.Abstractions.Users;
using EProject.Application.Authentication;
using EProject.Domain.Entities;
using EProject.Domain.Enums;

namespace EProject.Application.Queries;

public sealed class QueryService
{
    public const int MaxOpenQueriesPerUser = 5;
    public static readonly TimeSpan DuplicateWindow = TimeSpan.FromMinutes(15);

    public static readonly HashSet<string> AllowedTopics = new(StringComparer.Ordinal)
    {
        "Heritage Site Information",
        "Historical & Architectural Details",
        "Upcoming Events & Programmes",
        "Event Registration & Eligibility",
        "Visiting & Accessibility"
    };

    private static readonly Regex UrlRegex = new(@"(https?://|www\.)", RegexOptions.IgnoreCase | RegexOptions.Compiled);
    private static readonly Regex ControlCharRegex = new(@"[\x00-\x08\x0B\x0C\x0E-\x1F]", RegexOptions.Compiled);

    private readonly IQueryRepository _repo;
    private readonly IUserRepository _userRepo;
    private readonly IUserNotificationRepository? _notificationRepo;
    private readonly IEmailService? _emailService;
    private readonly AccountSecurityOptions? _securityOptions;

    public QueryService(
        IQueryRepository repo,
        IUserRepository userRepo,
        IUserNotificationRepository? notificationRepo = null,
        IEmailService? emailService = null,
        AccountSecurityOptions? securityOptions = null)
    {
        _repo = repo;
        _userRepo = userRepo;
        _notificationRepo = notificationRepo;
        _emailService = emailService;
        _securityOptions = securityOptions;
    }

    public async Task<IReadOnlyList<QueryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetAllAsync(ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<QueryDto>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var items = await _repo.GetByUserIdAsync(userId, ct);
        return items.Select(MapToDto).ToList();
    }

    public Task<int> GetPendingCountAsync(CancellationToken ct = default)
        => _repo.CountPendingAsync(ct);

    public async Task<(bool Success, string? Error, int? Id)> CreateAsync(int userId, CreateQueryRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.", null);

        var user = await _userRepo.GetByIdWithProfileAsync(userId, ct);
        if (user is null || !user.IsActive)
            return (false, "Account is not active.", null);

        if (!user.EmailVerified)
            return (false, "Please verify your email address before submitting a question.", null);

        var subject = (req.Subject ?? string.Empty).Trim();
        var message = (req.Message ?? string.Empty).Trim();

        if (!AllowedTopics.Contains(subject))
            return (false, "Please select a valid heritage or event topic.", null);

        if (string.IsNullOrWhiteSpace(message)) return (false, "Message is required.", null);
        if (message.Length < 10 || message.Length > 500)
            return (false, "Message must be between 10 and 500 characters.", null);

        if (UrlRegex.IsMatch(message) || ControlCharRegex.IsMatch(message))
            return (false, "Links and invalid characters are not allowed in questions.", null);

        var openCount = await _repo.CountOpenByUserIdAsync(userId, ct);
        if (openCount >= MaxOpenQueriesPerUser)
            return (false, $"You already have {MaxOpenQueriesPerUser} pending questions. Please wait for a response before submitting more.", null);

        var isDuplicate = await _repo.HasRecentDuplicateAsync(userId, message, DateTime.UtcNow.Subtract(DuplicateWindow), ct);
        if (isDuplicate)
            return (false, "You recently submitted this exact question. Please wait before sending it again.", null);

        var query = new Query
        {
            UserId = userId,
            Subject = subject,
            Message = message,
            Status = QueryStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(query, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, null, query.Id);
    }

    public async Task<(bool Success, string? Error)> ReplyAsync(int id, int adminId, ReplyQueryRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Response text is required.");

        var text = (req.ResponseText ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(text))
            return (false, "Response text is required.");
        if (text.Length > 2000)
            return (false, "Response text must not exceed 2000 characters.");

        var query = await _repo.GetByIdAsync(id, ct);
        if (query is null) return (false, "Query not found.");

        var response = new QueryResponse
        {
            QueryId = id,
            AdminUserId = adminId,
            ResponseText = text,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddResponseAsync(response, ct);

        query.Status = QueryStatus.Resolved;
        query.ResolvedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync(ct);

        if (_notificationRepo is not null)
        {
            var snippet = text.Length > 200 ? text[..197] + "..." : text;
            var notification = new UserNotification
            {
                UserId = query.UserId,
                Type = "QueryReply",
                Title = $"Reply to your inquiry: {query.Subject}",
                Message = snippet,
                LinkUrl = "/profile",
                IsRead = false,
                CreatedAtUtc = DateTime.UtcNow
            };
            await _notificationRepo.AddAsync(notification, ct);
            await _notificationRepo.SaveChangesAsync(ct);
        }

        if (_emailService is not null && !string.IsNullOrWhiteSpace(query.User?.Email))
        {
            var clientUrl = (_securityOptions?.ClientBaseUrl ?? "http://localhost:5173").TrimEnd('/');
            var profileUrl = $"{clientUrl}/profile";
            var safeUser = WebUtility.HtmlEncode(query.User.Username ?? "there");
            var safeSubject = WebUtility.HtmlEncode(query.Subject);
            var safeQuestion = WebUtility.HtmlEncode(query.Message);
            var safeReply = WebUtility.HtmlEncode(text).Replace("\n", "<br/>");
            var safeUrl = WebUtility.HtmlEncode(profileUrl);

            var htmlBody = $"""
                <div style="font-family: Arial, sans-serif; color: #1e293b; max-width: 600px; margin: 0 auto; border: 1px solid #e2e8f0; border-radius: 8px; padding: 24px;">
                    <h2 style="color: #9b3c2d; margin-top: 0;">HeritageTrail — Response to Your Inquiry</h2>
                    <p>Hello <strong>{safeUser}</strong>,</p>
                    <p>Our team has replied to your inquiry about <strong>{safeSubject}</strong>.</p>
                    <div style="background: #f8fafc; border-left: 4px solid #cbd5e1; padding: 12px 16px; margin: 16px 0;">
                        <p style="margin: 0 0 6px; font-size: 12px; color: #64748b; text-transform: uppercase;">Your question</p>
                        <p style="margin: 0;">{safeQuestion}</p>
                    </div>
                    <div style="background: #faf8f4; border-left: 4px solid #9b3c2d; padding: 12px 16px; margin: 16px 0;">
                        <p style="margin: 0 0 6px; font-size: 12px; color: #9b3c2d; text-transform: uppercase; font-weight: bold;">Admin reply</p>
                        <p style="margin: 0;">{safeReply}</p>
                    </div>
                    <p style="margin-top: 20px;">
                        <a href="{safeUrl}" style="display: inline-block; background: #9b3c2d; color: #ffffff; text-decoration: none; padding: 10px 18px; border-radius: 4px;">View in Your Profile</a>
                    </p>
                    <p style="font-size: 12px; color: #64748b; margin-top: 24px;">Thank you for exploring with HeritageTrail.</p>
                </div>
                """;

            try
            {
                await _emailService.SendAsync(
                    query.User.Email,
                    $"HeritageTrail: Reply to your inquiry \"{query.Subject}\"",
                    htmlBody,
                    isHtml: true,
                    ct);
            }
            catch
            {
                // Email delivery failure must not fail saving the admin reply
            }
        }

        return (true, null);
    }

    private static QueryDto MapToDto(Query x) => new()
    {
        Id = x.Id,
        UserId = x.UserId,
        Username = x.User?.Username ?? "Unknown",
        Email = x.User?.Email ?? "Unknown",
        Subject = x.Subject,
        Message = x.Message,
        Status = (int)x.Status,
        CreatedAt = x.CreatedAt,
        Responses = x.Responses.Select(r => new QueryResponseDto
        {
            Id = r.Id,
            AdminName = r.AdminUser?.Username ?? "Admin",
            ResponseText = r.ResponseText,
            CreatedAt = r.CreatedAt
        }).ToList()
    };
}
