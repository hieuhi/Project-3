using EProject.Application.Abstractions.Email;
using Microsoft.Extensions.Logging;

namespace EProject.Infrastructure.Email;

public sealed class MockEmailService : IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(
        string to,
        string subject,
        string body,
        bool isHtml = false,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "MOCK EMAIL | To: {To} | Subject: {Subject} | IsHtml: {IsHtml} | Body: {Body}",
            to,
            subject,
            isHtml,
            body);

        return Task.CompletedTask;
    }
}
