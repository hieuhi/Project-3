using EProject.Application.Abstractions.Security;
using EProject.Application.Abstractions.Users;
using EProject.Application.Users;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class RegisterServiceTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly RegisterService _sut;

    public RegisterServiceTests()
    {
        _sut = new RegisterService(_userRepo.Object, _hasher.Object);
    }

    [Fact]
    public async Task RegisterAsync_ShortUsername_ReturnsError()
    {
        var req = new RegisterRequest
        {
            Username = "ab",
            Email = "test@example.com",
            Password = "password123",
            FullName = "Test User"
        };

        var result = await _sut.RegisterAsync(req);

        Assert.False(result.Success);
        Assert.Equal("Username must be at least 3 characters.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateUsername_ReturnsError()
    {
        _userRepo.Setup(r => r.ExistsByUsernameAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var req = new RegisterRequest
        {
            Username = "alice",
            Email = "alice@example.com",
            Password = "password123",
            FullName = "Alice"
        };

        var result = await _sut.RegisterAsync(req);

        Assert.False(result.Success);
        Assert.Equal("Username is already in use.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ReturnsError()
    {
        _userRepo.Setup(r => r.ExistsByUsernameAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _userRepo.Setup(r => r.ExistsByEmailAsync("alice@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var req = new RegisterRequest
        {
            Username = "alice",
            Email = "alice@example.com",
            Password = "password123",
            FullName = "Alice"
        };

        var result = await _sut.RegisterAsync(req);

        Assert.False(result.Success);
        Assert.Equal("Email is already in use.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_ShortPassword_ReturnsError()
    {
        var req = new RegisterRequest
        {
            Username = "alice",
            Email = "alice@example.com",
            Password = "abc12",
            FullName = "Alice"
        };

        var result = await _sut.RegisterAsync(req);

        Assert.False(result.Success);
        Assert.Equal("Password must be at least 8 characters.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_PasswordWithoutDigit_ReturnsError()
    {
        var req = new RegisterRequest
        {
            Username = "alice",
            Email = "alice@example.com",
            Password = "onlyletters",
            FullName = "Alice"
        };

        var result = await _sut.RegisterAsync(req);

        Assert.False(result.Success);
        Assert.Equal("Password must contain at least one letter and one number.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_CreatesUser()
    {
        _userRepo.Setup(r => r.ExistsByUsernameAsync("alice", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _userRepo.Setup(r => r.ExistsByEmailAsync("alice@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _userRepo.Setup(r => r.GetRoleByNameAsync("User", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Role { Id = 2, Name = "User" });
        _hasher.Setup(h => h.Hash("password123")).Returns("hashed-pw");

        var req = new RegisterRequest
        {
            Username = "alice",
            Email = "alice@example.com",
            Password = "password123",
            FullName = "Alice"
        };

        var result = await _sut.RegisterAsync(req);

        Assert.True(result.Success);
        Assert.Null(result.Error);
        _userRepo.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
        _userRepo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
