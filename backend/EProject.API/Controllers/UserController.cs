using System.Security.Claims;
using System.Text.RegularExpressions;
using EProject.Application.Abstractions.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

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
    private static readonly Regex PhoneRegex = new(@"^[0-9+\-\s()]{7,30}$", RegexOptions.Compiled);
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
            emailVerified = user.EmailVerified,
            fullName = user.Profile?.FullName,
            dateOfBirth = user.Profile?.DateOfBirth,
            phoneNumber = user.Profile?.PhoneNumber,
            occupation = user.Profile?.Occupation
        });
    }

    [HttpPut("profile")]
    [EnableRateLimiting("strict")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest req, CancellationToken ct)
    {
        var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

        var fullName = (req.FullName ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(fullName))
            return BadRequest(new { message = "Full name is required." });
        if (fullName.Length > 150)
            return BadRequest(new { message = "Full name must not exceed 150 characters." });

        var phone = string.IsNullOrWhiteSpace(req.PhoneNumber) ? null : req.PhoneNumber.Trim();
        if (phone is not null && !PhoneRegex.IsMatch(phone))
            return BadRequest(new { message = "Invalid phone number format." });

        var occupation = string.IsNullOrWhiteSpace(req.Occupation) ? null : req.Occupation.Trim();
        if (occupation is not null && occupation.Length > 100)
            return BadRequest(new { message = "Occupation must not exceed 100 characters." });

        if (req.DateOfBirth.HasValue)
        {
            var dob = req.DateOfBirth.Value.Date;
            if (dob < new DateTime(1900, 1, 1) || dob > DateTime.UtcNow.Date)
                return BadRequest(new { message = "Date of birth must be between 1900-01-01 and today." });
        }

        var user = await _userRepo.GetByIdWithProfileAsync(userId, ct);
        if (user == null) return NotFound();

        if (user.Profile == null)
        {
            user.Profile = new EProject.Domain.Entities.UserProfile { UserId = userId };
        }

        user.Profile.FullName = fullName;
        user.Profile.DateOfBirth = req.DateOfBirth;
        user.Profile.PhoneNumber = phone;
        user.Profile.Occupation = occupation;
        user.Profile.UpdatedAt = DateTime.UtcNow;

        await _userRepo.SaveChangesAsync(ct);
        return Ok(new { message = "Profile updated successfully" });
    }
}
