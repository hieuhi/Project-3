using EProject.Application.Abstractions.Files;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/files")]
[Authorize(Roles = "Admin")]
public class FilesController : ControllerBase
{
    private readonly IFileUploadService _service;

    public FilesController(IFileUploadService service)
    {
        _service = service;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length <= 0)
            return BadRequest(new { message = "File is required." });

        await using var stream = file.OpenReadStream();
        var result = await _service.SaveAsync(stream, file.FileName, file.Length, cancellationToken);

        if (!result.Success) return BadRequest(new { message = result.Error });
        return Ok(new { url = result.Url });
    }
}