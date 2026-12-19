using EProject.Application.Abstractions.Content;
using EProject.Application.Abstractions.Security;
using EProject.Application.Content;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class ContactUsServiceTests
{
    private readonly Mock<IContactUsRepository> _repo = new();
    private readonly Mock<IHtmlSanitizer> _sanitizer = new();
    private readonly ContactUsService _sut;

    public ContactUsServiceTests()
    {
        _sanitizer.Setup(s => s.Sanitize(It.IsAny<string?>())).Returns<string?>(x => x ?? string.Empty);
        _repo.Setup(r => r.GetAsync(It.IsAny<CancellationToken>())).ReturnsAsync(new ContactUs { Id = 1 });
        _sut = new ContactUsService(_repo.Object, _sanitizer.Object);
    }

    [Theory]
    [InlineData("https://evil.com/?output=embed")]
    [InlineData("http://maps.google.com/maps?q=hanoi&output=embed")]
    [InlineData("javascript:alert(1)")]
    public async Task UpdateAsync_UntrustedMapEmbedUrl_ReturnsError(string badUrl)
    {
        var req = new UpdateContactUsRequest
        {
            Address = "123 Heritage St",
            Email = "info@heritagetrail.org",
            MapEmbedUrl = badUrl
        };

        var result = await _sut.UpdateAsync(req);

        Assert.False(result.Success);
        Assert.Contains("Google Maps URL", result.Error);
    }

    [Fact]
    public async Task UpdateAsync_ValidGoogleMapsEmbedUrl_Succeeds()
    {
        var req = new UpdateContactUsRequest
        {
            Address = "123 Heritage St",
            Email = "info@heritagetrail.org",
            MapEmbedUrl = "https://www.google.com/maps/embed?pb=!1m18"
        };

        var result = await _sut.UpdateAsync(req);

        Assert.True(result.Success);
        Assert.Null(result.Error);
    }
}
