using EProject.Application.Abstractions.Gallery;
using EProject.Application.Common;
using EProject.Domain.Entities;

namespace EProject.Application.Gallery;

public sealed class GalleryService
{
    private readonly IGalleryRepository _repo;

    public GalleryService(IGalleryRepository repo)
    {
        _repo = repo;
    }

    public async Task<IReadOnlyList<GalleryDto>> GetAllAsync(CancellationToken ct = default)
    {
        var items = await _repo.GetAllAsync(ct);
        return items.Select(x => new GalleryDto
        {
            Id = x.Id, ImageUrl = x.ImageUrl, Caption = x.Caption,
            DisplayOrder = x.DisplayOrder, IsActive = x.IsActive, CreatedAt = x.CreatedAt
        }).ToList();
    }

    public async Task<(bool Success, string? Error, GalleryDto? Data)> CreateAsync(CreateGalleryImageRequest? req, CancellationToken ct = default)
    {
        if (req is null || string.IsNullOrWhiteSpace(req.ImageUrl))
            return (false, "Image URL is required.", null);

        var imageUrl = req.ImageUrl.Trim();
        if (!SafeUrlValidator.IsValidImageUrl(imageUrl))
            return (false, "Image URL must be an http(s) URL or a /uploads/ path.", null);

        // If DisplayOrder is not provided, automatically use the highest order + 1
        int finalOrder = req.DisplayOrder ?? 0;
        if (req.DisplayOrder == null)
        {
            var existing = await _repo.GetAllAsync(ct);
            finalOrder = existing.Any() ? existing.Max(x => x.DisplayOrder) + 1 : 0;
        }

        var item = new GalleryImage
        {
            ImageUrl = imageUrl,
            Caption = req.Caption?.Trim(),
            DisplayOrder = finalOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _repo.AddAsync(item, ct);
        await _repo.SaveChangesAsync(ct);

        return (true, null, new GalleryDto
        {
            Id = item.Id, ImageUrl = item.ImageUrl, Caption = item.Caption,
            DisplayOrder = item.DisplayOrder, IsActive = item.IsActive, CreatedAt = item.CreatedAt
        });
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(int id, UpdateGalleryImageRequest? req, CancellationToken ct = default)
    {
        if (req is null) return (false, "Request is required.");
        var item = await _repo.GetByIdAsync(id, ct);
        if (item is null) return (false, "Not found.");

        item.Caption = req.Caption?.Trim();
        item.DisplayOrder = req.DisplayOrder ?? item.DisplayOrder;
        item.IsActive = req.IsActive;

        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id, CancellationToken ct = default)
    {
        var item = await _repo.GetByIdAsync(id, ct);
        if (item is null) return (false, "Not found.");
        
        _repo.Remove(item);
        await _repo.SaveChangesAsync(ct);
        return (true, null);
    }
}