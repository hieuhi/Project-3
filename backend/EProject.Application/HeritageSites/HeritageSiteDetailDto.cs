namespace EProject.Application.HeritageSites;

public sealed class HeritageSiteDetailDto
{
    public int Id { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string CategorySlug { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string? ShortDescription { get; set; }

    public string HistoricalBackground { get; set; } = string.Empty;

    public string ArchitectureAndSignificance { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public IReadOnlyList<HeritageSiteImageDto> Images { get; set; } = new List<HeritageSiteImageDto>();
}