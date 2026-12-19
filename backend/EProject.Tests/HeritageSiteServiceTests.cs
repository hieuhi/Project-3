using EProject.Application.Abstractions.Categories;
using EProject.Application.Abstractions.HeritageSites;
using EProject.Application.Abstractions.Security;
using EProject.Application.HeritageSites;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class HeritageSiteServiceTests
{
    private readonly Mock<IHeritageSiteRepository> _siteRepo = new();
    private readonly Mock<ICategoryRepository> _categoryRepo = new();
    private readonly Mock<IHtmlSanitizer> _sanitizer = new();
    private readonly HeritageSiteService _sut;

    public HeritageSiteServiceTests()
    {
        _sanitizer.Setup(s => s.Sanitize(It.IsAny<string?>())).Returns<string?>(h => (h ?? string.Empty).Replace("<script>", ""));
        _sut = new HeritageSiteService(_siteRepo.Object, _categoryRepo.Object, _sanitizer.Object);
    }

    [Fact]
    public async Task CreateAsync_InactiveCategory_ReturnsError()
    {
        _categoryRepo.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HeritageCategory { Id = 2, IsActive = false });

        var req = new CreateHeritageSiteRequest
        {
            CategoryId = 2,
            Name = "Site",
            Slug = "site",
            Location = "Hanoi",
            HistoricalBackground = "<p>History</p>",
            ArchitectureAndSignificance = "<p>Arch</p>"
        };

        var result = await _sut.CreateAsync(req, 1);

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateAsync_DuplicateSlug_ReturnsError()
    {
        _siteRepo.Setup(r => r.ExistsBySlugAsync("hoi-an", null, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var req = new CreateHeritageSiteRequest
        {
            CategoryId = 1,
            Name = "Hoi An",
            Slug = "hoi-an",
            Location = "Quang Nam",
            HistoricalBackground = "<p>History</p>",
            ArchitectureAndSignificance = "<p>Arch</p>"
        };

        var result = await _sut.CreateAsync(req, 1);

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_SanitizesHtmlAndCreates()
    {
        _categoryRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new HeritageCategory { Id = 1, Name = "Temples", IsActive = true });

        var req = new CreateHeritageSiteRequest
        {
            CategoryId = 1,
            Name = "Temple of Literature",
            Slug = "temple-of-literature",
            Location = "Hanoi",
            HistoricalBackground = "<p>History</p><script>bad</script>",
            ArchitectureAndSignificance = "<p>Architecture</p>"
        };

        var result = await _sut.CreateAsync(req, 1);

        Assert.True(result.Success);
        _sanitizer.Verify(s => s.Sanitize(req.HistoricalBackground), Times.Once);
        _sanitizer.Verify(s => s.Sanitize(req.ArchitectureAndSignificance), Times.Once);
        _siteRepo.Verify(r => r.AddAsync(It.IsAny<HeritageSite>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_NotFound_ReturnsError()
    {
        _siteRepo.Setup(r => r.GetByIdAsync(404, false, It.IsAny<CancellationToken>())).ReturnsAsync((HeritageSite?)null);
        var result = await _sut.DeleteAsync(404);
        Assert.False(result.Success);
    }
}
