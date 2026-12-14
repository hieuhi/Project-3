using EProject.Application.Abstractions.Authentication;
using EProject.Application.Abstractions.Security;
using EProject.Application.Abstractions.Users;
using EProject.Application.Authentication;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class LoginServiceTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly LoginService _sut;

    public LoginServiceTests()
    {
        _sut = new LoginService(_userRepo.Object, _hasher.Object, _jwt.Object);
    }

    [Fact]
    public async Task LoginAsync_NullRequest_ReturnsError()
    {
        var result = await _sut.LoginAsync(null);
        Assert.False(result.Success);
        Assert.Equal("Login request is required.", result.Error);
        Assert.Null(result.Token);
    }

    [Fact]
    public async Task LoginAsync_InactiveUser_ReturnsError()
    {
        _userRepo.Setup(r => r.GetByUsernameAsync("alice", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Username = "alice", IsActive = false, PasswordHash = "hash" });

        var result = await _sut.LoginAsync(new LoginRequest { Username = "alice", Password = "secret" });

        Assert.False(result.Success);
        Assert.Equal("User account is inactive.", result.Error);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ReturnsError()
    {
        var user = new User { Username = "alice", IsActive = true, PasswordHash = "hash" };
        _userRepo.Setup(r => r.GetByUsernameAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("wrong", "hash")).Returns(false);

        var result = await _sut.LoginAsync(new LoginRequest { Username = "alice", Password = "wrong" });

        Assert.False(result.Success);
        Assert.Equal("Invalid username or password.", result.Error);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsToken()
    {
        var user = new User { Username = "alice", IsActive = true, PasswordHash = "hash" };
        _userRepo.Setup(r => r.GetByUsernameAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("secret", "hash")).Returns(true);
        _jwt.Setup(j => j.CreateToken(user)).Returns("jwt-token-123");

        var result = await _sut.LoginAsync(new LoginRequest { Username = "alice", Password = "secret" });

        Assert.True(result.Success);
        Assert.Null(result.Error);
        Assert.Equal("jwt-token-123", result.Token);
    }
}
