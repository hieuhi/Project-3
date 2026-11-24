using EProject.Domain.Entities;

namespace EProject.Application.Abstractions.HeritageSites;

public interface IHeritageSiteRepository
{
    Task<(IReadOnlyList<HeritageSite> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        int? categoryId,
        string? search,
        bool? isFeatured,
        bool onlyActive,
        CancellationToken cancellationToken = default);

    Task<HeritageSite?> GetByIdAsync(
        int id,
        bool includeImages,
        CancellationToken cancellationToken = default);

    Task<HeritageSite?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySlugAsync(
        string slug,
        int? excludeId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<HeritageSite>> GetFeaturedAsync(
        int count,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        HeritageSite site,
        CancellationToken cancellationToken = default);

    Task<HeritageSiteImage?> GetImageByIdAsync(
        int imageId,
        CancellationToken cancellationToken = default);

    Task AddImageAsync(
        HeritageSiteImage image,
        CancellationToken cancellationToken = default);

    void RemoveImage(HeritageSiteImage image);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}