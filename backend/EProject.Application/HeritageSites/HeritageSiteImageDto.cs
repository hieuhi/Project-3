namespace EProject.Application.HeritageSites;

public sealed class HeritageSiteImageDto
{
    public int Id { get; set; }

    public string ImageUrl { get; set; } = string.Empty;

    public string? Caption { get; set; }

    public bool IsPrimary { get; set; }

    public int DisplayOrder { get; set; }
}