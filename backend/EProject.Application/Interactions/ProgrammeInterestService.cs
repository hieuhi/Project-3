using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Users;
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
        if (programme == null) return (false, "Sự kiện không tồn tại.");

                // Kiểm tra thời gian diễn ra sự kiện
        var today = DateTime.UtcNow;
        if (programme.StartDate < today) 
        {
            return (false, "Sự kiện này đã bắt đầu hoặc đã kết thúc, không thể đăng ký.");
        }
        if (programme.EndDate.HasValue && programme.EndDate.Value < today)
        {
            return (false, "Sự kiện này đã kết thúc, không thể đăng ký.");
        }
// 1. Kiểm tra giới hạn người tham gia
        if (programme.MaxParticipants.HasValue)
        {
            var currentApprovedCount = await _repo.CountApprovedByProgrammeIdAsync(req.ProgrammeId, ct);
            if (currentApprovedCount >= programme.MaxParticipants.Value)
                return (false, "Sự kiện đã đủ số lượng người tham gia.");
        }

        // 2. Kiểm tra độ tuổi
        if (programme.MinAge.HasValue)
        {
            var user = await _userRepo.GetByIdWithProfileAsync(userId, ct);
            if (user?.Profile?.DateOfBirth == null)
                return (false, "Vui lòng cập nhật ngày sinh trong hồ sơ cá nhân để đăng ký sự kiện này.");

            var age = DateTime.Today.Year - user.Profile.DateOfBirth.Value.Year;
            if (user.Profile.DateOfBirth.Value.Date > DateTime.Today.AddYears(-age)) age--;

            if (age < programme.MinAge.Value)
                return (false, $"Bạn chưa đủ {programme.MinAge.Value} tuổi để tham gia sự kiện này.");
        }

        // 3. Tạo đơn và Tự động duyệt (Approved)
        var interest = new ProgrammeInterest
        {
            ProgrammeId = req.ProgrammeId,
            UserId = userId,
            PhoneNumber = req.PhoneNumber?.Trim(),
            Message = req.Message?.Trim(),
            Status = ProgrammeInterestStatus.Approved, 
            CreatedAt = DateTime.UtcNow,
            ProcessedAt = DateTime.UtcNow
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

