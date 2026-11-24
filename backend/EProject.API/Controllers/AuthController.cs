using EProject.Application.Authentication;
using EProject.Application.Users;
using Microsoft.AspNetCore.Mvc;

namespace EProject.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly RegisterService _registerService;
    private readonly LoginService _loginService;

    public AuthController(
        RegisterService registerService,
        LoginService loginService)
    {
        _registerService = registerService;
        _loginService = loginService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _registerService.RegisterAsync(
            request,
            cancellationToken);

        if (!result.Success)
            return BadRequest(new { message = result.Error });

        return Ok(new
        {
            message = "Registration successful.",
            userId = result.UserId
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _loginService.LoginAsync(
            request,
            cancellationToken);

        if (!result.Success)
            return Unauthorized(new { message = result.Error });

        return Ok(new
        {
            message = "Login successful.",
            token = result.Token
        });
    }
}