using EProject.Application.Abstractions.Categories;
using EProject.Application.Abstractions.HeritageSites;
using EProject.Application.Abstractions.Security;
using EProject.Application.Common;
using EProject.Domain.Entities;

namespace EProject.Application.HeritageSites;

public sealed class HeritageSiteService
{
    private readonly IHeritageSiteRepository _repository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IHtmlSanitizer _sanitizer;

    public HeritageSiteService(
        IHeritageSiteRepository repository,
        ICategoryRepository categoryRepository,
        IHtmlSanitizer sanitizer)
    {
        _repository = repository;
        _categoryRepository = categoryRepository;
        _sanitizer = sanitizer;
    }

    public async Task<PagedResult<HeritageSiteListItemDto>> GetPagedAsync(
        int page,
        int pageSize,
        int? categoryId,
        string? search,
        bool? isFeatured,
        CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 12;
        if (pageSize > 100) pageSize = 100;

        var (items, total) = await _repository.GetPagedAsync(
            page, pageSize, categoryId, search, isFeatured,
            onlyActive: true,
            cancellationToken);

        var dtos = items.Select(MapToListDto).ToList();

        return new PagedResult<HeritageSiteListItemDto>
        {
            Items = dtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            TotalPages = (int)Math.Ceiling(total / (double)pageSize)
        };
    }

    public async Task<(bool Success, string? Error, HeritageSiteDetailDto? Data)> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return (false, "Slug is required.", null);

        var site = await _repository.GetBySlugAsync(
            slug.Trim().ToLowerInvariant(),
            cancellationToken);

        if (site is null || !site.IsActive)
            return (false, "Heritage site not found.", null);

        return (true, null, MapToDetailDto(site));
    }

    public async Task<(bool Success, string? Error, HeritageSiteDetailDto? Data)> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return (false, "Invalid id.", null);

        var site = await _repository.GetByIdAsync(
            id, includeImages: true, cancellationToken);

        if (site is null)
            return (false, "Heritage site not found.", null);

        return (true, null, MapToDetailDto(site));
    }

    public async Task<IReadOnlyList<HeritageSiteListItemDto>> GetFeaturedAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        if (count < 1) count = 6;
        if (count > 24) count = 24;

        var items = await _repository.GetFeaturedAsync(count, cancellationToken);
        return items.Select(MapToListDto).ToList();
    }

    public async Task<(bool Success, string? Error, HeritageSiteDetailDto? Data)> CreateAsync(
        CreateHeritageSiteRequest? request,
        int? createdByUserId,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return (false, "Request is required.", null);

        var name = (request.Name ?? string.Empty).Trim();
        var slug = (request.Slug ?? string.Empty).Trim().ToLowerInvariant();
        var location = (request.Location ?? string.Empty).Trim();
        var shortDescription = request.ShortDescription?.Trim();
        var historical = _sanitizer.Sanitize(request.HistoricalBackground);
        var architecture = _sanitizer.Sanitize(request.ArchitectureAndSignificance);

        if (string.IsNullOrWhiteSpace(name))
            return (false, "Name is required.", null);

        if (name.Length > 200)
            return (false, "Name must not exceed 200 characters.", null);

        if (string.IsNullOrWhiteSpace(slug))
            return (false, "Slug is required.", null);

        if (slug.Length > 200)
            return (false, "Slug must not exceed 200 characters.", null);

        if (!IsValidSlug(slug))
            return (false, "Slug must contain only lowercase letters, digits, and hyphens.", null);

        if (string.IsNullOrWhiteSpace(location))
            return (false, "Location is required.", null);

        if (location.Length > 300)
            return (false, "Location must not exceed 300 characters.", null);

        if (shortDescription is not null && shortDescription.Length > 500)
            return (false, "Short description must not exceed 500 characters.", null);

        if (string.IsNullOrWhiteSpace(historical))
            return (false, "Historical background is required.", null);

        if (string.IsNullOrWhiteSpace(architecture))
            return (false, "Architecture and significance is required.", null);

        var category = await _categoryRepository.GetByIdAsync(
            request.CategoryId, cancellationToken);

        if (category is null || !category.IsActive)
            return (false, "Category not found.", null);

        if (await _repository.ExistsBySlugAsync(slug, null, cancellationToken))
            return (false, "Slug is already in use.", null);

        var site = new HeritageSite
        {
            CategoryId = category.Id,
            Name = name,
            Slug = slug,
            Location = location,
            ShortDescription = shortDescription,
            HistoricalBackground = historical,
            ArchitectureAndSignificance = architecture,
            IsFeatured = request.IsFeatured,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedByUserId = createdByUserId,
            UpdatedByUserId = createdByUserId
        };

        await _repository.AddAsync(site, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        site.Category = category;

        return (true, null, MapToDetailDto(site));
    }

    public async Task<(bool Success, string? Error, HeritageSiteDetailDto? Data)> UpdateAsync(
        int id,
        UpdateHeritageSiteRequest? request,
        int? updatedByUserId,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return (false, "Request is required.", null);

        if (id <= 0)
            return (false, "Invalid id.", null);

        var site = await _repository.GetByIdAsync(id, includeImages: true, cancellationToken);

        if (site is null)
            return (false, "Heritage site not found.", null);

        var name = (request.Name ?? string.Empty).Trim();
        var location = (request.Location ?? string.Empty).Trim();
        var shortDescription = request.ShortDescription?.Trim();
        var historical = _sanitizer.Sanitize(request.HistoricalBackground);
        var architecture = _sanitizer.Sanitize(request.ArchitectureAndSignificance);

        if (string.IsNullOrWhiteSpace(name))
            return (false, "Name is required.", null);

        if (name.Length > 200)
            return (false, "Name must not exceed 200 characters.", null);

        if (string.IsNullOrWhiteSpace(location))
            return (false, "Location is required.", null);

        if (location.Length > 300)
            return (false, "Location must not exceed 300 characters.", null);

        if (shortDescription is not null && shortDescription.Length > 500)
            return (false, "Short description must not exceed 500 characters.", null);

        if (string.IsNullOrWhiteSpace(historical))
            return (false, "Historical background is required.", null);

        if (string.IsNullOrWhiteSpace(architecture))
            return (false, "Architecture and significance is required.", null);

        var category = await _categoryRepository.GetByIdAsync(
            request.CategoryId, cancellationToken);

        if (category is null || !category.IsActive)
            return (false, "Category not found.", null);

        site.CategoryId = category.Id;
        site.Name = name;
        site.Location = location;
        site.ShortDescription = shortDescription;
        site.HistoricalBackground = historical;
        site.ArchitectureAndSignificance = architecture;
        site.IsFeatured = request.IsFeatured;
        site.IsActive = request.IsActive;
        site.UpdatedAt = DateTime.UtcNow;
        site.UpdatedByUserId = updatedByUserId;
        site.Category = category;

        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null, MapToDetailDto(site));
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return (false, "Invalid id.");

        var site = await _repository.GetByIdAsync(id, includeImages: false, cancellationToken);

        if (site is null)
            return (false, "Heritage site not found.");

        if (!site.IsActive)
            return (true, null);

        site.IsActive = false;
        site.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null);
    }

    public async Task<(bool Success, string? Error, HeritageSiteImageDto? Data)> AddImageAsync(
        int siteId,
        CreateHeritageSiteImageRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return (false, "Request is required.", null);

        if (siteId <= 0)
            return (false, "Invalid site id.", null);

        var site = await _repository.GetByIdAsync(siteId, includeImages: true, cancellationToken);

        if (site is null)
            return (false, "Heritage site not found.", null);

        var url = (request.ImageUrl ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(url))
            return (false, "Image URL is required.", null);

        if (url.Length > 500)
            return (false, "Image URL must not exceed 500 characters.", null);

        if (!IsHttpOrHttpsOrRelative(url))
            return (false, "Image URL must start with http://, https://, or /.", null);

        var caption = request.Caption?.Trim();

        if (caption is not null && caption.Length > 300)
            return (false, "Caption must not exceed 300 characters.", null);

        if (request.IsPrimary && site.Images.Count > 0)
        {
            foreach (var existing in site.Images)
            {
                existing.IsPrimary = false;
            }
        }

        var image = new HeritageSiteImage
        {
            HeritageSiteId = site.Id,
            ImageUrl = url,
            Caption = caption,
            IsPrimary = request.IsPrimary,
            DisplayOrder = request.DisplayOrder,
            UploadedAt = DateTime.UtcNow
        };

        await _repository.AddImageAsync(image, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null, new HeritageSiteImageDto
        {
            Id = image.Id,
            ImageUrl = image.ImageUrl,
            Caption = image.Caption,
            IsPrimary = image.IsPrimary,
            DisplayOrder = image.DisplayOrder
        });
    }

    public async Task<(bool Success, string? Error)> DeleteImageAsync(
        int imageId,
        CancellationToken cancellationToken = default)
    {
        if (imageId <= 0)
            return (false, "Invalid image id.");

        var image = await _repository.GetImageByIdAsync(imageId, cancellationToken);

        if (image is null)
            return (false, "Image not found.");

        _repository.RemoveImage(image);

        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> SetPrimaryImageAsync(
        int imageId,
        CancellationToken cancellationToken = default)
    {
        if (imageId <= 0)
            return (false, "Invalid image id.");

        var image = await _repository.GetImageByIdAsync(imageId, cancellationToken);

        if (image is null)
            return (false, "Image not found.");

        var site = await _repository.GetByIdAsync(
            image.HeritageSiteId, includeImages: true, cancellationToken);

        if (site is null)
            return (false, "Heritage site not found.");

        foreach (var img in site.Images)
        {
            img.IsPrimary = img.Id == imageId;
        }

        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null);
    }

    private static bool IsValidSlug(string slug)
    {
        foreach (var ch in slug)
        {
            if (!(ch >= 'a' && ch <= 'z')
                && !(ch >= '0' && ch <= '9')
                && ch != '-')
            {
                return false;
            }
        }

        return slug.Length > 0;
    }

    private static bool IsHttpOrHttpsOrRelative(string url)
    {
        return url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
            || url.StartsWith("/", StringComparison.Ordinal);
    }

    private static HeritageSiteListItemDto MapToListDto(HeritageSite site)
    {
        return new HeritageSiteListItemDto
        {
            Id = site.Id,
            Name = site.Name,
            Slug = site.Slug,
            Location = site.Location,
            ShortDescription = site.ShortDescription,
            IsFeatured = site.IsFeatured,
            CategoryId = site.CategoryId,
            CategoryName = site.Category?.Name ?? string.Empty,
            CategorySlug = site.Category?.Slug ?? string.Empty,
            PrimaryImageUrl = site.Images
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.DisplayOrder)
                .Select(i => i.ImageUrl)
                .FirstOrDefault()
        };
    }

    private static HeritageSiteDetailDto MapToDetailDto(HeritageSite site)
    {
        return new HeritageSiteDetailDto
        {
            Id = site.Id,
            CategoryId = site.CategoryId,
            CategoryName = site.Category?.Name ?? string.Empty,
            CategorySlug = site.Category?.Slug ?? string.Empty,
            Name = site.Name,
            Slug = site.Slug,
            Location = site.Location,
            ShortDescription = site.ShortDescription,
            HistoricalBackground = site.HistoricalBackground,
            ArchitectureAndSignificance = site.ArchitectureAndSignificance,
            IsFeatured = site.IsFeatured,
            IsActive = site.IsActive,
            CreatedAt = site.CreatedAt,
            UpdatedAt = site.UpdatedAt,
            Images = site.Images
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.DisplayOrder)
                .Select(i => new HeritageSiteImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl,
                    Caption = i.Caption,
                    IsPrimary = i.IsPrimary,
                    DisplayOrder = i.DisplayOrder
                })
                .ToList()
        };
    }
}