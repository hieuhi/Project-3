using EProject.Application.Abstractions.HeritageSites;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class HeritageSiteRepository : IHeritageSiteRepository
{
    private readonly AppDbContext _dbContext;

    public HeritageSiteRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<(IReadOnlyList<HeritageSite> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        int? categoryId,
        string? search,
        bool? isFeatured,
        bool onlyActive,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.HeritageSites
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Images)
            .AsQueryable();

        if (onlyActive)
        {
            query = query.Where(x => x.IsActive);
        }

        if (categoryId.HasValue && categoryId.Value > 0)
        {
            query = query.Where(x => x.CategoryId == categoryId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(x =>
                x.Name.Contains(term) ||
                x.Location.Contains(term) ||
                (x.ShortDescription != null && x.ShortDescription.Contains(term)));
        }

        if (isFeatured.HasValue)
        {
            query = query.Where(x => x.IsFeatured == isFeatured.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(x => x.IsFeatured)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<HeritageSite?> GetByIdAsync(
        int id,
        bool includeImages,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.HeritageSites
            .Include(x => x.Category)
            .AsQueryable();

        if (includeImages)
        {
            query = query.Include(x => x.Images);
        }

        return await query.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<HeritageSite?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.HeritageSites
            .Include(x => x.Category)
            .Include(x => x.Images)
            .FirstOrDefaultAsync(x => x.Slug == slug, cancellationToken);
    }

    public Task<bool> ExistsBySlugAsync(
        string slug,
        int? excludeId,
        CancellationToken cancellationToken = default)
    {
        var query = _dbContext.HeritageSites.Where(x => x.Slug == slug);

        if (excludeId.HasValue)
        {
            query = query.Where(x => x.Id != excludeId.Value);
        }

        return query.AnyAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<HeritageSite>> GetFeaturedAsync(
        int count,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.HeritageSites
            .AsNoTracking()
            .Include(x => x.Category)
            .Include(x => x.Images)
            .Where(x => x.IsActive && x.IsFeatured)
            .OrderByDescending(x => x.CreatedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        HeritageSite site,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.HeritageSites.AddAsync(site, cancellationToken);
    }

    public Task<HeritageSiteImage?> GetImageByIdAsync(
        int imageId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.HeritageSiteImages
            .FirstOrDefaultAsync(x => x.Id == imageId, cancellationToken);
    }

    public async Task AddImageAsync(
        HeritageSiteImage image,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.HeritageSiteImages.AddAsync(image, cancellationToken);
    }

    public void RemoveImage(HeritageSiteImage image)
    {
        _dbContext.HeritageSiteImages.Remove(image);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}