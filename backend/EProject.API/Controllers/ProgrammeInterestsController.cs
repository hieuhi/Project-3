using EProject.Application.Interactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/programme-interests")]
public class ProgrammeInterestsController : ControllerBase
{
    private readonly ProgrammeInterestService _service;
    public ProgrammeInterestsController(ProgrammeInterestService service) => _service = service;

    [HttpPost]
    [Authorize]
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> Register([FromBody] CreateProgrammeInterestRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var res = await _service.RegisterAsync(userId, req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        
        return Ok(new { message = "Registration successful. We will contact you as soon as possible!" });
    }

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMyInterests(CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var list = await _service.GetByUserIdAsync(userId, ct);
        return Ok(list);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var list = await _service.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpPut("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateInterestStatusRequest req, CancellationToken ct)
    {
        var res = await _service.UpdateStatusAsync(id, req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(new { message = "Status updated successfully" });
    }
}