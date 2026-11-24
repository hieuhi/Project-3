namespace EProject.Application.Abstractions.Security;

public interface IHtmlSanitizer
{
    string Sanitize(string? html);
}