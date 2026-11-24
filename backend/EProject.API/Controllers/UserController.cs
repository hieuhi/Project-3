using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "User")]
public class UserController : ControllerBase
{
    [HttpGet("profile")]
    public IActionResult Profile()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var username = User.Identity?.Name;
        var email = User.FindFirstValue(ClaimTypes.Email);

        return Ok(new
        {
            message = "User access granted.",
            userId,
            username,
            email,
            role = "User"
        });
    }
}