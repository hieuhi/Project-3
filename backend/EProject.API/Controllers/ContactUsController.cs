using EProject.Application.Content;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/contact-us")]
public class ContactUsController : ControllerBase
{
    private readonly ContactUsService _service;

    public ContactUsController(ContactUsService service)
    {
        _service = service;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Get(CancellationToken ct)
    {
        var data = await _service.GetAsync(ct);
        if (data is null) return NotFound();
        return Ok(data);
    }

    [HttpPut]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update([FromBody] UpdateContactUsRequest request, CancellationToken ct)
    {
        var result = await _service.UpdateAsync(request, ct);
        if (!result.Success) return BadRequest(new { message = result.Error });
        return Ok(new { message = "Updated successfully." });
    }
}