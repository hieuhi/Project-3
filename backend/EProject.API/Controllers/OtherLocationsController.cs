using EProject.Application.OtherLocations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/other-locations")]
public class OtherLocationsController : ControllerBase
{
    private readonly OtherLocationService _service;
    public OtherLocationsController(OtherLocationService service) => _service = service;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var list = await _service.GetActiveAsync(ct);
        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateOtherLocationRequest req, CancellationToken ct)
    {
        var res = await _service.CreateAsync(req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(res.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateOtherLocationRequest req, CancellationToken ct)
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

    [HttpPost("{id:int}/images")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddImage(int id, [FromBody] AddOtherLocationImageRequest req, CancellationToken ct)
    {
        var res = await _service.AddImageAsync(id, req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(res.Data);
    }

    [HttpDelete("images/{imageId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteImage(int imageId, CancellationToken ct)
    {
        var res = await _service.DeleteImageAsync(imageId, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return NoContent();
    }
}