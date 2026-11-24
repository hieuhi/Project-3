using EProject.Application.HeritageSites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/heritage-sites")]
public class HeritageSitesController : ControllerBase
{
    private readonly HeritageSiteService _service;

    public HeritageSitesController(HeritageSiteService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? search = null,
        [FromQuery] bool? isFeatured = null,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetPagedAsync(
            page, pageSize, categoryId, search, isFeatured, cancellationToken);

        return Ok(result);
    }

    [HttpGet("featured")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeatured(
        [FromQuery] int count = 6,
        CancellationToken cancellationToken = default)
    {
        var result = await _service.GetFeaturedAsync(count, cancellationToken);
        return Ok(result);
    }

    [HttpGet("id/{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetByIdAsync(id, cancellationToken);

        if (!result.Success)
            return NotFound(new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpGet("{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetBySlug(
        string slug,
        CancellationToken cancellationToken)
    {
        var result = await _service.GetBySlugAsync(slug, cancellationToken);

        if (!result.Success)
            return NotFound(new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateHeritageSiteRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var result = await _service.CreateAsync(request, userId, cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return CreatedAtAction(
            nameof(GetBySlug),
            new { slug = result.Data!.Slug },
            result.Data);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] UpdateHeritageSiteRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var result = await _service.UpdateAsync(id, request, userId, cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        var result = await _service.DeleteAsync(id, cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return NoContent();
    }

    [HttpPost("{siteId:int}/images")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> AddImage(
        int siteId,
        [FromBody] CreateHeritageSiteImageRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _service.AddImageAsync(siteId, request, cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(result.Data);
    }

    [HttpDelete("images/{imageId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteImage(
        int imageId,
        CancellationToken cancellationToken)
    {
        var result = await _service.DeleteImageAsync(imageId, cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return NoContent();
    }

    [HttpPut("images/{imageId:int}/primary")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> SetPrimaryImage(
        int imageId,
        CancellationToken cancellationToken)
    {
        var result = await _service.SetPrimaryImageAsync(imageId, cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new { message = "Primary image updated." });
    }

    private int? GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (int.TryParse(value, out var id))
        {
            return id;
        }

        return null;
    }
}