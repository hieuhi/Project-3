namespace EProject.Application.HeritageSites;

public sealed class HeritageSiteListItemDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string? ShortDescription { get; set; }

    public bool IsFeatured { get; set; }

    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string CategorySlug { get; set; } = string.Empty;

    public string? PrimaryImageUrl { get; set; }
}