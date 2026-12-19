using EProject.Application.Abstractions.Email;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public sealed class EmailTestController : ControllerBase
{
    private readonly IEmailService _emailService;
    private readonly IWebHostEnvironment _env;

    public EmailTestController(IEmailService emailService, IWebHostEnvironment env)
    {
        _emailService = emailService;
        _env = env;
    }

    [HttpPost("send")]
    public async Task<IActionResult> Send(
        [FromBody] EmailTestRequest request,
        CancellationToken cancellationToken)
    {
        if (!_env.IsDevelopment())
            return NotFound();

        if (request is null ||
            string.IsNullOrWhiteSpace(request.To))
        {
            return BadRequest(new
            {
                message = "Recipient email is required."
            });
        }

        await _emailService.SendAsync(
            request.To.Trim(),
            request.Subject?.Trim() ?? "EProject Test Email",
            request.Body ?? "This is a test email from EProject.",
            request.IsHtml,
            cancellationToken);

        return Ok(new
        {
            message = "Email request processed successfully."
        });
    }
}

public sealed class EmailTestRequest
{
    public string To { get; set; } = string.Empty;

    public string? Subject { get; set; }

    public string? Body { get; set; }

    public bool IsHtml { get; set; }
}
