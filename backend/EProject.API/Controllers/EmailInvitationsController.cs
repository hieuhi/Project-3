using EProject.Application.Interactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/email-invitations")]
public class EmailInvitationsController : ControllerBase
{
    private readonly EmailInvitationService _service;
    public EmailInvitationsController(EmailInvitationService service) => _service = service;

    [HttpPost]
    [Authorize]
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> SendInvite([FromBody] CreateEmailInvitationRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var res = await _service.SendInviteAsync(userId, req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        
        return Ok(new { message = "Invitation email sent successfully!" });
    }
}