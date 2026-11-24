using EProject.Application.Gallery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/gallery")]
public class GalleryController : ControllerBase
{
    private readonly GalleryService _service;
    public GalleryController(GalleryService service) => _service = service;

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var list = await _service.GetAllAsync(ct);
        return Ok(list);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateGalleryImageRequest req, CancellationToken ct)
    {
        var res = await _service.CreateAsync(req, ct);
        if (!res.Success) return BadRequest(new { message = res.Error });
        return Ok(res.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateGalleryImageRequest req, CancellationToken ct)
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