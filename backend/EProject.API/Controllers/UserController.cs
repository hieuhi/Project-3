using EProject.Application.Abstractions.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EProject.API.Controllers;

public class UpdateProfileRequest
{
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Occupation { get; set; }
}

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "User")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepo;

    public UserController(IUserRepository userRepo)
    {
        _userRepo = userRepo;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> Profile(CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var user = await _userRepo.GetByIdWithProfileAsync(userId, ct);
        if (user == null) return NotFound();

        return Ok(new
        {
            username = user.Username,
            email = user.Email,
            fullName = user.Profile?.FullName,
            dateOfBirth = user.Profile?.DateOfBirth,
            phoneNumber = user.Profile?.PhoneNumber,
            occupation = user.Profile?.Occupation
        });
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var user = await _userRepo.GetByIdWithProfileAsync(userId, ct);
        if (user == null) return NotFound();

        if (user.Profile == null)
        {
            user.Profile = new EProject.Domain.Entities.UserProfile { UserId = userId };
        }

        user.Profile.FullName = req.FullName;
        user.Profile.DateOfBirth = req.DateOfBirth;
        user.Profile.PhoneNumber = req.PhoneNumber;
        user.Profile.Occupation = req.Occupation;
        user.Profile.UpdatedAt = DateTime.UtcNow;

        await _userRepo.SaveChangesAsync(ct);
        return Ok(new { message = "Cập nhật thông tin thành công" });
    }
}
