using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Users;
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

    public ProgrammeInterestService(
        IProgrammeInterestRepository repo,
        IProgrammeRepository programmeRepo,
        IUserRepository userRepo)
    {
        _repo = repo;
        _programmeRepo = programmeRepo;
        _userRepo = userRepo;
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

            return (true, null);
        }
        finally
        {
            gate.Release();
        }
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
