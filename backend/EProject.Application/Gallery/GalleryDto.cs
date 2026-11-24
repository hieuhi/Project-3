namespace EProject.Application.Gallery;
public sealed class GalleryDto
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int? DisplayOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}
public sealed class CreateGalleryImageRequest
{
    public string ImageUrl { get; set; } = string.Empty;
    public string? Caption { get; set; }
    public int? DisplayOrder { get; set; }
}
public sealed class UpdateGalleryImageRequest
{
    public string? Caption { get; set; }
    public int? DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}