using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.HeritageSites;
using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Users;
using EProject.Application.Interactions;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class EmailInvitationServiceTests
{
    private readonly Mock<IEmailInvitationRepository> _repo = new();
    private readonly Mock<IEmailService> _emailService = new();
    private readonly Mock<IHeritageSiteRepository> _siteRepo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly EmailInvitationService _sut;

    public EmailInvitationServiceTests()
    {
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 1, IsActive = true, EmailVerified = true });
        _siteRepo.Setup(r => r.GetByIdAsync(1, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HeritageSite { Id = 1, Name = "Temple of Literature", IsActive = true });
        _sut = new EmailInvitationService(_repo.Object, _emailService.Object, _siteRepo.Object, _userRepo.Object);
    }

    [Fact]
    public async Task SendInviteAsync_UnverifiedSender_ReturnsError()
    {
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 2, IsActive = true, EmailVerified = false });

        var req = new CreateEmailInvitationRequest
        {
            HeritageSiteId = 1,
            RecipientEmail = "friend@example.com"
        };

        var result = await _sut.SendInviteAsync(2, req);

        Assert.False(result.Success);
        Assert.Contains("verify your email", result.Error);
        _emailService.Verify(
            e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SendInviteAsync_MessageWithUrl_ReturnsError()
    {
        var req = new CreateEmailInvitationRequest
        {
            HeritageSiteId = 1,
            RecipientEmail = "friend@example.com",
            PersonalMessage = "Click https://phishing.example now"
        };

        var result = await _sut.SendInviteAsync(1, req);

        Assert.False(result.Success);
        Assert.Contains("Links", result.Error);
    }

    [Fact]
    public async Task SendInviteAsync_InvalidEmail_ReturnsError()
    {
        var req = new CreateEmailInvitationRequest
        {
            HeritageSiteId = 1,
            RecipientEmail = "not-an-email"
        };

        var result = await _sut.SendInviteAsync(1, req);

        Assert.False(result.Success);
        Assert.Equal("Invalid recipient email format.", result.Error);
        _emailService.Verify(
            e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task SendInviteAsync_MissingSite_ReturnsError()
    {
        _siteRepo.Setup(r => r.GetByIdAsync(999, false, It.IsAny<CancellationToken>()))
            .ReturnsAsync((HeritageSite?)null);

        var req = new CreateEmailInvitationRequest
        {
            HeritageSiteId = 999,
            RecipientEmail = "friend@example.com"
        };

        var result = await _sut.SendInviteAsync(1, req);

        Assert.False(result.Success);
        Assert.Equal("Heritage site not found.", result.Error);
    }

    [Fact]
    public async Task SendInviteAsync_TooLongMessage_ReturnsError()
    {
        var req = new CreateEmailInvitationRequest
        {
            HeritageSiteId = 1,
            RecipientEmail = "friend@example.com",
            PersonalMessage = new string('a', 1001)
        };

        var result = await _sut.SendInviteAsync(1, req);

        Assert.False(result.Success);
        Assert.Contains("1000", result.Error);
    }

    [Fact]
    public async Task SendInviteAsync_HtmlInNameAndMessage_IsHtmlEncoded()
    {
        string? capturedBody = null;
        _emailService
            .Setup(e => e.SendAsync(
                "friend@example.com",
                It.IsAny<string>(),
                It.IsAny<string>(),
                true,
                It.IsAny<CancellationToken>()))
            .Callback<string, string, string, bool, CancellationToken>((_, _, body, _, _) => capturedBody = body)
            .Returns(Task.CompletedTask);

        var req = new CreateEmailInvitationRequest
        {
            HeritageSiteId = 1,
            RecipientEmail = "friend@example.com",
            RecipientName = "<script>alert(1)</script>",
            PersonalMessage = "<img src=x onerror=alert(2)>"
        };

        var result = await _sut.SendInviteAsync(1, req);

        Assert.True(result.Success);
        Assert.NotNull(capturedBody);
        Assert.DoesNotContain("<script>", capturedBody);
        Assert.DoesNotContain("<img", capturedBody);
        Assert.Contains("&lt;script&gt;", capturedBody);
        Assert.Contains("&lt;img", capturedBody);
        _repo.Verify(r => r.AddAsync(It.IsAny<EmailInvitation>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SendInviteAsync_LongSmtpError_TruncatesErrorMessage()
    {
        EmailInvitation? saved = null;
        _repo.Setup(r => r.AddAsync(It.IsAny<EmailInvitation>(), It.IsAny<CancellationToken>()))
            .Callback<EmailInvitation, CancellationToken>((inv, _) => saved = inv)
            .Returns(Task.CompletedTask);

        _emailService
            .Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), true, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException(new string('E', 800)));

        var req = new CreateEmailInvitationRequest
        {
            HeritageSiteId = 1,
            RecipientEmail = "friend@example.com"
        };

        var result = await _sut.SendInviteAsync(1, req);

        Assert.False(result.Success);
        Assert.NotNull(saved);
        Assert.NotNull(saved!.ErrorMessage);
        Assert.Equal(500, saved.ErrorMessage!.Length);
    }
}
