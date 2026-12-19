using EProject.Application.Members;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class MemberServiceTests
{
    private readonly Mock<IMemberRepository> _repo = new();
    private readonly MemberService _sut;

    public MemberServiceTests()
    {
        _sut = new MemberService(_repo.Object);
    }

    [Fact]
    public async Task UpdateMemberStatusAsync_LockMember_DisablesAndRevokesTokens()
    {
        var user = new User { Id = 10, Username = "alice", IsActive = true, TokenVersion = 1 };
        _repo.Setup(r => r.GetMemberByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await _sut.UpdateMemberStatusAsync(10, isActive: false);

        Assert.True(result.Success);
        Assert.False(user.IsActive);
        Assert.Equal(2, user.TokenVersion);
        _repo.Verify(r => r.RevokeRefreshTokensAndSaveAsync(user, true, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateMemberStatusAsync_UnlockMember_EnablesAndResetsLockout()
    {
        var user = new User
        {
            Id = 10,
            Username = "alice",
            IsActive = false,
            FailedLoginCount = 4,
            LockoutEndUtc = DateTime.UtcNow.AddMinutes(10)
        };
        _repo.Setup(r => r.GetMemberByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(user);

        var result = await _sut.UpdateMemberStatusAsync(10, isActive: true);

        Assert.True(result.Success);
        Assert.True(user.IsActive);
        Assert.Equal(0, user.FailedLoginCount);
        Assert.Null(user.LockoutEndUtc);
        _repo.Verify(r => r.RevokeRefreshTokensAndSaveAsync(user, false, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateMemberStatusAsync_MemberNotFound_ReturnsError()
    {
        _repo.Setup(r => r.GetMemberByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var result = await _sut.UpdateMemberStatusAsync(999, isActive: false);

        Assert.False(result.Success);
        Assert.Equal("Member not found.", result.Error);
    }
}
