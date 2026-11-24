using EProject.Application.Abstractions.Categories;
using EProject.Domain.Entities;
using EProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace EProject.Infrastructure.Repositories;

public sealed class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _dbContext;

    public CategoryRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IReadOnlyList<HeritageCategory>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.HeritageCategories
            .Where(c => c.IsActive)
            .OrderBy(c => c.DisplayOrder)
            .ThenBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<HeritageCategory?> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.HeritageCategories
            .FirstOrDefaultAsync(c => c.Slug == slug, cancellationToken);
    }

    public Task<HeritageCategory?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.HeritageCategories
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public Task<bool> ExistsBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.HeritageCategories
            .AnyAsync(c => c.Slug == slug, cancellationToken);
    }

    public Task<bool> HasSitesAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        return _dbContext.HeritageSites
            .AnyAsync(s => s.CategoryId == categoryId, cancellationToken);
    }

    public async Task AddAsync(
        HeritageCategory category,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.HeritageCategories.AddAsync(category, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}