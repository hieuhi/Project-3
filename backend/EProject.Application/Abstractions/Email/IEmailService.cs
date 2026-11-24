namespace EProject.Application.Abstractions.Email;

public interface IEmailService
{
    Task SendAsync(
        string to,
        string subject,
        string body,
        bool isHtml = false,
        CancellationToken cancellationToken = default);
}
