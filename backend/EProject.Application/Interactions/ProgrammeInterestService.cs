using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Users;
using EProject.Application.Common;
using EProject.Domain.Entities;
using EProject.Domain.Enums;

namespace EProject.Application.Interactions;

public sealed class ProgrammeInterestService
{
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
        if (programme == null) return (false, "Programme does not exist.");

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
// 1. Check participant limit
        if (programme.MaxParticipants.HasValue)
        {
            var currentApprovedCount = await _repo.CountApprovedByProgrammeIdAsync(req.ProgrammeId, ct);
            if (currentApprovedCount >= programme.MaxParticipants.Value)
                return (false, "The programme has reached its maximum number of participants.");
        }

        // 2. Check age requirement
        if (programme.MinAge.HasValue)
        {
            var user = await _userRepo.GetByIdWithProfileAsync(userId, ct);
            if (user?.Profile?.DateOfBirth == null)
                return (false, "Please update your date of birth in your profile to register for this programme.");

            var age = DateTime.Today.Year - user.Profile.DateOfBirth.Value.Year;
            if (user.Profile.DateOfBirth.Value.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < programme.MinAge.Value)
                return (false, $"You must be at least {programme.MinAge.Value} years old to join this programme.");
        }

        var phone = req.PhoneNumber?.Trim();
        var msg = req.Message?.Trim();
        if (phone is not null && phone.Length > 50)
            return (false, "Phone number must not exceed 50 characters.");
        if (msg is not null && msg.Length > 1000)
            return (false, "Message must not exceed 1000 characters.");

        if (await _repo.ExistsAsync(req.ProgrammeId, userId, ct))
            return (false, "You have already registered for this programme.");

        // 3. Create registration and auto-approve (Approved)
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

    public async Task<IReadOnlyList<ProgrammeInterestAdminDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetAllWithDetailsAsync(ct);
        return items.Select(x => new ProgrammeInterestAdminDto
        {
            Id = x.Id, ProgrammeId = x.ProgrammeId, ProgrammeTitle = x.Programme?.Title ?? "Unknown",
            Username = x.User?.Username ?? "Unknown", Email = x.User?.Email ?? "Unknown",
            PhoneNumber = x.PhoneNumber, Message = x.Message, Status = (int)x.Status, CreatedAt = x.CreatedAt
        }).ToList();
    }

    public async Task<IReadOnlyList<ProgrammeInterestAdminDto>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        var items = await _repo.GetByUserIdAsync(userId, ct);
        return items.Select(x => new ProgrammeInterestAdminDto
        {
            Id = x.Id, ProgrammeId = x.ProgrammeId, ProgrammeTitle = x.Programme?.Title ?? "Unknown",
            Username = x.User?.Username ?? "Unknown", Email = x.User?.Email ?? "Unknown",
            PhoneNumber = x.PhoneNumber, Message = x.Message, Status = (int)x.Status, CreatedAt = x.CreatedAt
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

