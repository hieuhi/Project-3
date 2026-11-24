namespace EProject.Application.HeritageSites;

public sealed class CreateHeritageSiteRequest
{
    public int CategoryId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    public string Location { get; set; } = string.Empty;

    public string? ShortDescription { get; set; }

    public string HistoricalBackground { get; set; } = string.Empty;

    public string ArchitectureAndSignificance { get; set; } = string.Empty;

    public bool IsFeatured { get; set; }
}