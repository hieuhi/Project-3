using EProject.Application.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/queries")]
public class QueriesController : ControllerBase
{
    private readonly QueryService _service;
    public QueriesController(QueryService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var list = await _service.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpGet("pending-count")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetPendingCount(CancellationToken ct)
    {
        var count = await _service.GetPendingCountAsync(ct);
        return Ok(new { count });
    }

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMyQueries(CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var list = await _service.GetByUserIdAsync(userId, ct);
        return Ok(list);
    }

    [HttpPost]
    [Authorize] // Allow any authenticated user to submit a query
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> Create([FromBody] CreateQueryRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var res = await _service.CreateAsync(userId, req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(new { message = "Query submitted successfully", id = res.Id });
    }

    [HttpPost("{id:int}/reply")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Reply(int id, [FromBody] ReplyQueryRequest req, CancellationToken ct)
    {
        var adminIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(adminIdStr, out var adminId)) return Unauthorized();

        var res = await _service.ReplyAsync(id, adminId, req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(new { message = "Reply sent successfully" });
    }
}