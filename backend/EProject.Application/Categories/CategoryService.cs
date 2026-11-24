using EProject.Application.Abstractions.Categories;
using EProject.Domain.Entities;

namespace EProject.Application.Categories;

public sealed class CategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetActiveAsync(
        CancellationToken cancellationToken = default)
    {
        var categories = await _repository.GetActiveAsync(cancellationToken);

        return categories
            .Select(MapToDto)
            .ToList();
    }

    public async Task<(bool Success, string? Error, CategoryDto? Data)> GetBySlugAsync(
        string slug,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(slug))
            return (false, "Slug is required.", null);

        var category = await _repository.GetBySlugAsync(
            slug.Trim().ToLowerInvariant(),
            cancellationToken);

        if (category is null || !category.IsActive)
            return (false, "Category not found.", null);

        return (true, null, MapToDto(category));
    }

    public async Task<(bool Success, string? Error, CategoryDto? Data)> CreateAsync(
        CreateCategoryRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return (false, "Category request is required.", null);

        var name = (request.Name ?? string.Empty).Trim();
        var slug = (request.Slug ?? string.Empty).Trim().ToLowerInvariant();
        var description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            return (false, "Name is required.", null);

        if (name.Length > 100)
            return (false, "Name must not exceed 100 characters.", null);

        if (string.IsNullOrWhiteSpace(slug))
            return (false, "Slug is required.", null);

        if (slug.Length > 100)
            return (false, "Slug must not exceed 100 characters.", null);

        if (!IsValidSlug(slug))
            return (false, "Slug must contain only lowercase letters, digits, and hyphens.", null);

        if (description is not null && description.Length > 500)
            return (false, "Description must not exceed 500 characters.", null);

        if (await _repository.ExistsBySlugAsync(slug, cancellationToken))
            return (false, "Slug is already in use.", null);

        var category = new HeritageCategory
        {
            Name = name,
            Slug = slug,
            Description = description,
            DisplayOrder = request.DisplayOrder,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(category, cancellationToken);
        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null, MapToDto(category));
    }

    public async Task<(bool Success, string? Error, CategoryDto? Data)> UpdateAsync(
        int id,
        UpdateCategoryRequest? request,
        CancellationToken cancellationToken = default)
    {
        if (request is null)
            return (false, "Category request is required.", null);

        if (id <= 0)
            return (false, "Invalid category id.", null);

        var category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
            return (false, "Category not found.", null);

        var name = (request.Name ?? string.Empty).Trim();
        var description = request.Description?.Trim();

        if (string.IsNullOrWhiteSpace(name))
            return (false, "Name is required.", null);

        if (name.Length > 100)
            return (false, "Name must not exceed 100 characters.", null);

        if (description is not null && description.Length > 500)
            return (false, "Description must not exceed 500 characters.", null);

        category.Name = name;
        category.Description = description;
        category.DisplayOrder = request.DisplayOrder;
        category.IsActive = request.IsActive;

        await _repository.SaveChangesAsync(cancellationToken);

        return (true, null, MapToDto(category));
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        if (id <= 0)
            return (false, "Invalid category id.");

        var category = await _repository.GetByIdAsync(id, cancellationToken);

        if (category is null)
            return (false, "Category not found.");

        if (!category.IsActive)
            return (true, null);

        if (await _repository.HasSitesAsync(id, cancellationToken))
            return (false, "Cannot deactivate category while it has heritage sites.");

        category.IsActive = false;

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

    private static CategoryDto MapToDto(HeritageCategory category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            DisplayOrder = category.DisplayOrder,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        };
    }
}