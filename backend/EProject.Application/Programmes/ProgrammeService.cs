using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Security;
using EProject.Application.Common;
using EProject.Domain.Entities;
using EProject.Domain.Enums;

namespace EProject.Application.Programmes;

public sealed class ProgrammeService
{
    private readonly IProgrammeRepository _repo;
    private readonly IHtmlSanitizer _sanitizer;

    public ProgrammeService(IProgrammeRepository repo, IHtmlSanitizer sanitizer)
    {
        _repo = repo;
        _sanitizer = sanitizer;
    }

    public async Task<IReadOnlyList<ProgrammeDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetAllAsync(ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<(bool Success, string? Error, ProgrammeDto? Data)> CreateAsync(CreateProgrammeRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.", null);

        var title = (req.Title ?? "").Trim();
        var slug = (req.Slug ?? "").Trim().ToLowerInvariant();
        var fullDesc = _sanitizer.Sanitize(req.FullDescription);

        if (string.IsNullOrWhiteSpace(title)) return (false, "Title is required.", null);
        if (string.IsNullOrWhiteSpace(slug)) return (false, "Slug is required.", null);
        if (string.IsNullOrWhiteSpace(fullDesc)) return (false, "Full description is required.", null);
        if (req.StartDate == default) return (false, "Start date is required.", null);
        if (req.EndDate.HasValue && req.EndDate.Value < req.StartDate) return (false, "End date must be after start date.", null);

        var coverUrl = string.IsNullOrWhiteSpace(req.CoverImageUrl) ? null : req.CoverImageUrl.Trim();
        if (coverUrl is not null && !SafeUrlValidator.IsValidImageUrl(coverUrl))
            return (false, "Cover image URL must be an http(s) URL or a /uploads/ path.", null);

        if (await _repo.ExistsBySlugAsync(slug, null, ct)) return (false, "Slug already in use.", null);

        var item = new Programme
        {
            Title = title, Slug = slug,
            ShortDescription = req.ShortDescription?.Trim(),
            FullDescription = fullDesc,
            ProgrammeType = (ProgrammeType)req.ProgrammeType,
            Location = req.Location?.Trim(),
            StartDate = req.StartDate,
            EndDate = req.EndDate,
            CoverImageUrl = coverUrl,
            MinAge = req.MinAge,
            IsFree = req.IsFree,
            MaxParticipants = req.MaxParticipants,
            IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(item, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, null, MapToDto(item));
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(int id, UpdateProgrammeRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.");
        var item = await _repo.GetByIdAsync(id, ct);
        if (item is null) return (false, "Not found.");

        var title = (req.Title ?? "").Trim();
        var fullDesc = _sanitizer.Sanitize(req.FullDescription);

        if (string.IsNullOrWhiteSpace(title)) return (false, "Title is required.");
        if (string.IsNullOrWhiteSpace(fullDesc)) return (false, "Full description is required.");
        if (req.StartDate == default) return (false, "Start date is required.");
        if (req.EndDate.HasValue && req.EndDate.Value < req.StartDate) return (false, "End date must be after start date.");

        var coverUrl = string.IsNullOrWhiteSpace(req.CoverImageUrl) ? null : req.CoverImageUrl.Trim();
        if (coverUrl is not null && !SafeUrlValidator.IsValidImageUrl(coverUrl))
            return (false, "Cover image URL must be an http(s) URL or a /uploads/ path.");

        item.Title = title;
        item.ShortDescription = req.ShortDescription?.Trim();
        item.FullDescription = fullDesc;
        item.ProgrammeType = (ProgrammeType)req.ProgrammeType;
        item.Location = req.Location?.Trim();
        item.StartDate = req.StartDate;
        item.EndDate = req.EndDate;
        item.CoverImageUrl = coverUrl;
        item.MinAge = req.MinAge;
        item.IsFree = req.IsFree;
        item.MaxParticipants = req.MaxParticipants;
        item.IsActive = req.IsActive;
        item.UpdatedAt = DateTime.UtcNow;

        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _repo.GetByIdAsync(id, ct);
        if (item is null) return (false, "Not found.");

        item.IsActive = false;
        item.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    private static ProgrammeDto MapToDto(Programme x) => new()
    {
        Id = x.Id, Title = x.Title, Slug = x.Slug,
        ShortDescription = x.ShortDescription, FullDescription = x.FullDescription,
        ProgrammeType = (int)x.ProgrammeType, Location = x.Location,
        StartDate = x.StartDate, EndDate = x.EndDate,
        CoverImageUrl = x.CoverImageUrl, IsActive = x.IsActive,
        MinAge = x.MinAge,
        IsFree = x.IsFree,
        MaxParticipants = x.MaxParticipants
    };
}
