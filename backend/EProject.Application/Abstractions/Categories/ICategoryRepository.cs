using EProject.Domain.Entities;

namespace EProject.Application.Abstractions.Categories;

public interface ICategoryRepository
{
    Task<IReadOnlyList<HeritageCategory>> GetActiveAsync(
        CancellationToken cancellationToken = default);

    Task<HeritageCategory?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<HeritageCategory?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default);

    Task<bool> HasSitesAsync(
        int categoryId,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        HeritageCategory category,
        CancellationToken cancellationToken = default);

    Task SaveChangesAsync(
        CancellationToken cancellationToken = default);
}