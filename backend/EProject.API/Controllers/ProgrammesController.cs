using EProject.Application.Programmes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/programmes")]
public class ProgrammesController : ControllerBase
{
    private readonly ProgrammeService _service;
    public ProgrammesController(ProgrammeService service) => _service = service;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var list = await _service.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateProgrammeRequest req, CancellationToken ct)
    {
        var res = await _service.CreateAsync(req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(res.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProgrammeRequest req, CancellationToken ct)
    {
        var res = await _service.UpdateAsync(id, req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(new { message = "Updated" });
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var res = await _service.DeleteAsync(id, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return NoContent();
    }
}