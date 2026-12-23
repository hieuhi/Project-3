using EProject.Application.Abstractions.OtherLocations;
using EProject.Application.Abstractions.Security;
using EProject.Application.Common;
using EProject.Domain.Entities;

namespace EProject.Application.OtherLocations;

public sealed class OtherLocationService
{
    private readonly IOtherLocationRepository _repo;
    private readonly IHtmlSanitizer _sanitizer;

    public OtherLocationService(IOtherLocationRepository repo, IHtmlSanitizer sanitizer)
    {
        _repo = repo;
        _sanitizer = sanitizer;
    }

    public async Task<IReadOnlyList<OtherLocationDto>> GetActiveAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetActiveAsync(ct);
        return items.Select(MapToDto).ToList();
    }

    public async Task<(bool Success, string? Error, OtherLocationDto? Data)> CreateAsync(CreateOtherLocationRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.", null);
        
        var name = (req.Name ?? "").Trim();
        var slug = (req.Slug ?? "").Trim().ToLowerInvariant();
        var loc = (req.Location ?? "").Trim();
        var desc = _sanitizer.Sanitize(req.Description);

        if (string.IsNullOrWhiteSpace(name)) return (false, "Name is required.", null);
        if (string.IsNullOrWhiteSpace(slug)) return (false, "Slug is required.", null);
        if (string.IsNullOrWhiteSpace(loc)) return (false, "Location is required.", null);
        if (string.IsNullOrWhiteSpace(desc)) return (false, "Description is required.", null);

        if (await _repo.ExistsBySlugAsync(slug, null, ct)) return (false, "Slug already in use.", null);

        var item = new OtherHeritageLocation
        {
            Name = name, Slug = slug, Location = loc, Description = desc,
            IsActive = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(item, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, null, MapToDto(item));
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(int id, UpdateOtherLocationRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.");
        var item = await _repo.GetByIdAsync(id, false, ct);
        if (item is null) return (false, "Not found.");

        item.Name = (req.Name ?? "").Trim();
        item.Location = (req.Location ?? "").Trim();
        item.Description = _sanitizer.Sanitize(req.Description);
        item.IsActive = req.IsActive;
        item.UpdatedAt = DateTime.UtcNow;

        if (string.IsNullOrWhiteSpace(item.Name) || string.IsNullOrWhiteSpace(item.Location))
            return (false, "Name and Location are required.");

        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _repo.GetByIdAsync(id, false, ct);
        if (item is null) return (false, "Not found.");
        
        item.IsActive = false;
        item.UpdatedAt = DateTime.UtcNow;
        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error, OtherLocationImageDto? Data)> AddImageAsync(int id, AddOtherLocationImageRequest? req, CancellationToken ct = default)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.ImageUrl)) return (false, "Image URL is required.", null);

        var imageUrl = req.ImageUrl.Trim();
        if (!SafeUrlValidator.IsValidImageUrl(imageUrl))
            return (false, "Image URL must be an http(s) URL or a /uploads/ path.", null);
        
        var item = await _repo.GetByIdAsync(id, true, ct);
        if (item is null) return (false, "Not found.", null);

        if (req.IsPrimary && item.Images.Count > 0)
        {
            foreach (var img in item.Images) img.IsPrimary = false;
        }

        var newImg = new OtherHeritageLocationImage
        {
            OtherHeritageLocationId = id,
            ImageUrl = imageUrl,
            Caption = req.Caption,
            IsPrimary = req.IsPrimary || item.Images.Count == 0,
            UploadedAt = DateTime.UtcNow
        };

        await _repo.AddImageAsync(newImg, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, null, new OtherLocationImageDto { Id = newImg.Id, ImageUrl = newImg.ImageUrl, Caption = newImg.Caption, IsPrimary = newImg.IsPrimary });
    }

    public async Task<(bool Success, string? Error)> DeleteImageAsync(int imageId, CancellationToken ct = default)
    {
        var img = await _repo.GetImageByIdAsync(imageId, ct);
        if (img is null) return (false, "Image not found.");
        _repo.RemoveImage(img);
        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    private static OtherLocationDto MapToDto(OtherHeritageLocation x) => new()
    {
        Id = x.Id, Name = x.Name, Slug = x.Slug, Location = x.Location,
        Description = x.Description, IsActive = x.IsActive,
        Images = x.Images.OrderByDescending(i => i.IsPrimary).Select(i => new OtherLocationImageDto
        {
            Id = i.Id, ImageUrl = i.ImageUrl, Caption = i.Caption, IsPrimary = i.IsPrimary
        }).ToList()
    };
}