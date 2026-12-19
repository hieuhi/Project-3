using EProject.Application.Members;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

public sealed record UpdateMemberStatusRequest(bool IsActive);

[ApiController]
[Route("api/members")]
[Authorize(Roles = "Admin")]
public class MembersController : ControllerBase
{
    private readonly MemberService _service;

    public MembersController(MemberService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var list = await _service.GetMembersAsync(ct);
        return Ok(list);
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        [FromBody] UpdateMemberStatusRequest request,
        CancellationToken ct)
    {
        var result = await _service.UpdateMemberStatusAsync(id, request.IsActive, ct);
        if (!result.Success)
            return NotFound(new { message = result.Error });

        return Ok(new
        {
            message = request.IsActive ? "Member account activated." : "Member account locked."
        });
    }
}
