using EProject.Application.Abstractions.Content;
using EProject.Application.Abstractions.Gallery;
using EProject.Application.Abstractions.OtherLocations;
using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Security;
using EProject.Application.Content;
using EProject.Application.Gallery;
using EProject.Application.OtherLocations;
using EProject.Application.Programmes;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class ContentAndCatalogServiceTests
{
    private readonly Mock<IHtmlSanitizer> _sanitizer = new();

    public ContentAndCatalogServiceTests()
    {
        _sanitizer.Setup(s => s.Sanitize(It.IsAny<string?>())).Returns<string?>(h => (h ?? string.Empty).Replace("<script>", ""));
    }

    [Fact]
    public async Task AboutUsUpdateAsync_SanitizesBodyHtml()
    {
        var repo = new Mock<IAboutUsRepository>();
        var section = new AboutUsSection { Id = 1, Title = "Mission" };
        repo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(section);

        var sut = new AboutUsService(repo.Object, _sanitizer.Object);
        var res = await sut.UpdateAsync(1, new UpdateAboutUsRequest { Title = "Mission", BodyHtml = "<p>Hi</p><script>" });

        Assert.True(res.Success);
        Assert.Equal("<p>Hi</p>", section.BodyHtml);
    }

    [Fact]
    public async Task AboutUsUpdateAsync_NotFound_ReturnsError()
    {
        var repo = new Mock<IAboutUsRepository>();
        repo.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((AboutUsSection?)null);

        var sut = new AboutUsService(repo.Object, _sanitizer.Object);
        var res = await sut.UpdateAsync(99, new UpdateAboutUsRequest { Title = "Mission", BodyHtml = "<p>Hi</p>" });

        Assert.False(res.Success);
    }

    [Fact]
    public async Task ProgrammeCreateAsync_ValidRequest_SanitizesDescription()
    {
        var repo = new Mock<IProgrammeRepository>();
        var sut = new ProgrammeService(repo.Object, _sanitizer.Object);

        var res = await sut.CreateAsync(new CreateProgrammeRequest
        {
            Title = "Lantern Walk",
            Slug = "lantern-walk",
            FullDescription = "<p>Join us</p><script>",
            StartDate = DateTime.UtcNow.AddDays(10),
            MaxParticipants = 30,
            MinAge = 12,
            IsFree = true
        });

        Assert.True(res.Success);
        Assert.Equal("<p>Join us</p>", res.Data!.FullDescription);
        repo.Verify(r => r.AddAsync(It.IsAny<Programme>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GalleryCreateAsync_MissingImageUrl_ReturnsError()
    {
        var repo = new Mock<IGalleryRepository>();
        var sut = new GalleryService(repo.Object);

        var res = await sut.CreateAsync(new CreateGalleryImageRequest { ImageUrl = "   " });

        Assert.False(res.Success);
    }

    [Fact]
    public async Task GalleryCreateAsync_UnsafeImageUrl_ReturnsError()
    {
        var repo = new Mock<IGalleryRepository>();
        var sut = new GalleryService(repo.Object);

        var jsRes = await sut.CreateAsync(new CreateGalleryImageRequest { ImageUrl = "javascript:alert(1)" });
        var dataRes = await sut.CreateAsync(new CreateGalleryImageRequest { ImageUrl = "data:image/svg+xml,<svg/>" });

        Assert.False(jsRes.Success);
        Assert.False(dataRes.Success);
    }

    [Fact]
    public async Task ProgrammeCreateAsync_UnsafeCoverUrl_ReturnsError()
    {
        var repo = new Mock<IProgrammeRepository>();
        var sut = new ProgrammeService(repo.Object, _sanitizer.Object);

        var res = await sut.CreateAsync(new CreateProgrammeRequest
        {
            Title = "Bad Cover",
            Slug = "bad-cover",
            FullDescription = "<p>Desc</p>",
            StartDate = DateTime.UtcNow.AddDays(5),
            CoverImageUrl = "javascript:alert(1)"
        });

        Assert.False(res.Success);
    }

    [Fact]
    public async Task OtherLocationAddImageAsync_UnsafeImageUrl_ReturnsError()
    {
        var repo = new Mock<IOtherLocationRepository>();
        var sut = new OtherLocationService(repo.Object, _sanitizer.Object);

        var res = await sut.AddImageAsync(1, new AddOtherLocationImageRequest { ImageUrl = "javascript:alert(1)" });

        Assert.False(res.Success);
    }

    [Fact]
    public async Task GalleryCreateAsync_ValidRequest_Succeeds()
    {
        var repo = new Mock<IGalleryRepository>();
        var sut = new GalleryService(repo.Object);

        var res = await sut.CreateAsync(new CreateGalleryImageRequest { ImageUrl = "/uploads/a.png", Caption = "Sunset", DisplayOrder = 1 });

        Assert.True(res.Success);
        Assert.Equal("Sunset", res.Data!.Caption);
    }

    [Fact]
    public async Task OtherLocationCreateAsync_ValidRequest_SanitizesDescription()
    {
        var repo = new Mock<IOtherLocationRepository>();
        var sut = new OtherLocationService(repo.Object, _sanitizer.Object);

        var res = await sut.CreateAsync(new CreateOtherLocationRequest
        {
            Name = "Ancient Well",
            Slug = "ancient-well",
            Location = "Hoi An",
            Description = "<p>Historic</p><script>"
        });

        Assert.True(res.Success);
        Assert.Equal("<p>Historic</p>", res.Data!.Description);
    }
}
