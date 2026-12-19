using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Interactions;
using EProject.Application.Interactions;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class EmailInvitationServiceTests
{
    private readonly Mock<IEmailInvitationRepository> _repo = new();
    private readonly Mock<IEmailService> _emailService = new();
    private readonly EmailInvitationService _sut;

    public EmailInvitationServiceTests()
    {
        _sut = new EmailInvitationService(_repo.Object, _emailService.Object);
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
}
