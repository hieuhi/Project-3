using EProject.Application.Abstractions.Interactions;
using EProject.Domain.Entities;
using EProject.Domain.Enums;

namespace EProject.Application.Interactions;

public sealed class ProgrammeInterestService
{
    private readonly IProgrammeInterestRepository _repo;

    public ProgrammeInterestService(IProgrammeInterestRepository repo)
    {
        _repo = repo;
    }

    public async Task<(bool Success, string? Error)> RegisterAsync(int userId, CreateProgrammeInterestRequest? req, CancellationToken ct = default)
    {
        if (req is null || req.ProgrammeId <= 0) return (false, "Invalid request.");

        var interest = new ProgrammeInterest
        {
            ProgrammeId = req.ProgrammeId,
            UserId = userId,
            PhoneNumber = req.PhoneNumber?.Trim(),
            Message = req.Message?.Trim(),
            Status = ProgrammeInterestStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(interest, ct);
        await _repo.SaveChangesAsync(ct);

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