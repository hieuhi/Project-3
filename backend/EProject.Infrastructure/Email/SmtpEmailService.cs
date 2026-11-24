using EProject.Application.Abstractions.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using MimeKit;

namespace EProject.Infrastructure.Email;

public sealed class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;

    public SmtpEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(
        string to,
        string subject,
        string body,
        bool isHtml = false,
        CancellationToken cancellationToken = default)
    {
        var host = _configuration["Email:Smtp:Host"]
            ?? throw new InvalidOperationException(
                "Email SMTP host is not configured.");

        var portValue = _configuration["Email:Smtp:Port"];

        if (!int.TryParse(portValue, out var port))
        {
            throw new InvalidOperationException(
                "Email SMTP port is not configured correctly.");
        }

        var username = _configuration["Email:Smtp:Username"]
            ?? throw new InvalidOperationException(
                "Email SMTP username is not configured.");

        var password = _configuration["Email:Smtp:Password"]
            ?? throw new InvalidOperationException(
                "Email SMTP password is not configured.");

        var from = _configuration["Email:From"]
            ?? throw new InvalidOperationException(
                "Email sender address is not configured.");

        var message = new MimeMessage();

        message.From.Add(
            MailboxAddress.Parse(from));

        message.To.Add(
            MailboxAddress.Parse(to));

        message.Subject = subject;

        var builder = new BodyBuilder();

        if (isHtml)
        {
            builder.HtmlBody = body;
        }
        else
        {
            builder.TextBody = body;
        }

        message.Body = builder.ToMessageBody();

        using var client = new SmtpClient();

        await client.ConnectAsync(
            host,
            port,
            SecureSocketOptions.StartTls,
            cancellationToken);

        await client.AuthenticateAsync(
            username,
            password,
            cancellationToken);

        await client.SendAsync(
            message,
            cancellationToken);

        await client.DisconnectAsync(
            true,
            cancellationToken);
    }
}
