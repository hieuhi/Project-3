namespace EProject.Application.Content;
public sealed class AboutUsDto
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
public sealed class UpdateAboutUsRequest
{
    public string Title { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
}