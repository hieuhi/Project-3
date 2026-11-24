namespace EProject.Application.Content;
public sealed class ContactUsDto
{
    public int Id { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? MapEmbedUrl { get; set; }
    public string? Description { get; set; }
}
public sealed class UpdateContactUsRequest
{
    public string Address { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? MapEmbedUrl { get; set; }
    public string? Description { get; set; }
}