using EProject.Application.Abstractions.Authentication;
using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Security;
using EProject.Application.Abstractions.Users;
using EProject.Application.Authentication;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class AccountSecurityServiceTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly Mock<IEmailService> _email = new();
    private readonly AccountSecurityService _sut;

    public AccountSecurityServiceTests()
    {
        _sut = new AccountSecurityService(
            _userRepo.Object,
            _hasher.Object,
            _jwt.Object,
            _email.Object,
            new AccountSecurityOptions("https://heritagetrail.example"));
    }

    [Fact]
    public async Task RefreshAsync_ValidToken_RotatesTokenAndReturnsNewAccessToken()
    {
        var user = new User { Id = 1, Username = "alice", IsActive = true };
        var existing = new RefreshToken
        {
            UserId = 1,
            TokenHash = "old-hash",
            ExpiresAtUtc = DateTime.UtcNow.AddDays(1),
            User = user
        };

        _jwt.Setup(j => j.HashToken("raw-old")).Returns("old-hash");
        _jwt.Setup(j => j.GenerateSecureToken()).Returns("raw-new");
        _jwt.Setup(j => j.HashToken("raw-new")).Returns("new-hash");
        _jwt.Setup(j => j.CreateToken(user)).Returns("new-access-jwt");
        _userRepo.Setup(r => r.GetRefreshTokenByHashAsync("old-hash", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var result = await _sut.RefreshAsync("raw-old", "127.0.0.1");

        Assert.True(result.Success);
        Assert.Equal("new-access-jwt", result.AccessToken);
        Assert.Equal("raw-new", result.RefreshToken);
        Assert.NotNull(existing.RevokedAtUtc);
        Assert.Equal("new-hash", existing.ReplacedByTokenHash);
        _userRepo.Verify(r => r.AddRefreshTokenAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RefreshAsync_RevokedToken_Fails()
    {
        var existing = new RefreshToken
        {
            UserId = 1,
            TokenHash = "old-hash",
            ExpiresAtUtc = DateTime.UtcNow.AddDays(1),
            RevokedAtUtc = DateTime.UtcNow.AddMinutes(-5),
            User = new User { Id = 1, IsActive = true }
        };

        _jwt.Setup(j => j.HashToken("raw-old")).Returns("old-hash");
        _userRepo.Setup(r => r.GetRefreshTokenByHashAsync("old-hash", It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);

        var result = await _sut.RefreshAsync("raw-old", "127.0.0.1");

        Assert.False(result.Success);
    }

    [Fact]
    public async Task ChangePasswordAsync_ValidRequest_IncrementsTokenVersionAndRevokesTokens()
    {
        var user = new User { Id = 1, IsActive = true, PasswordHash = "old-hash", TokenVersion = 0 };
        _userRepo.Setup(r => r.GetByIdWithRolesAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(h => h.Verify("OldPass123", "old-hash")).Returns(true);
        _hasher.Setup(h => h.Hash("NewPass456")).Returns("new-hash");

        var result = await _sut.ChangePasswordAsync(1, "OldPass123", "NewPass456");

        Assert.True(result.Success);
        Assert.Equal("new-hash", user.PasswordHash);
        Assert.Equal(1, user.TokenVersion);
        _userRepo.Verify(r => r.RevokeAllRefreshTokensAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ResetPasswordAsync_ValidToken_UpdatesPasswordAndClearsToken()
    {
        var user = new User
        {
            Id = 1,
            Email = "alice@example.com",
            IsActive = true,
            PasswordResetTokenHash = "hash-123",
            PasswordResetExpiresUtc = DateTime.UtcNow.AddMinutes(15),
            TokenVersion = 2
        };

        _userRepo.Setup(r => r.GetByEmailAsync("alice@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _jwt.Setup(j => j.HashToken("reset-tok")).Returns("hash-123");
        _hasher.Setup(h => h.Hash("NewStrong1")).Returns("hashed-new");

        var result = await _sut.ResetPasswordAsync("alice@example.com", "reset-tok", "NewStrong1");

        Assert.True(result.Success);
        Assert.Null(user.PasswordResetTokenHash);
        Assert.Null(user.PasswordResetExpiresUtc);
        Assert.Equal(3, user.TokenVersion);
        _userRepo.Verify(r => r.RevokeAllRefreshTokensAsync(1, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task VerifyEmailAsync_ValidToken_MarksEmailVerified()
    {
        var user = new User
        {
            Id = 1,
            Email = "alice@example.com",
            EmailVerified = false,
            EmailVerificationTokenHash = "v-hash",
            EmailVerificationExpiresUtc = DateTime.UtcNow.AddHours(2)
        };

        _userRepo.Setup(r => r.GetByEmailAsync("alice@example.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _jwt.Setup(j => j.HashToken("v-tok")).Returns("v-hash");

        var result = await _sut.VerifyEmailAsync("alice@example.com", "v-tok");

        Assert.True(result.Success);
        Assert.True(user.EmailVerified);
        Assert.Null(user.EmailVerificationTokenHash);
    }
}
