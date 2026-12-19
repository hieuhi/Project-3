using EProject.Application.Abstractions.Categories;
using EProject.Application.Categories;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repo = new();
    private readonly CategoryService _sut;

    public CategoryServiceTests()
    {
        _sut = new CategoryService(_repo.Object);
    }

    [Fact]
    public async Task CreateAsync_DuplicateSlug_ReturnsError()
    {
        _repo.Setup(r => r.ExistsBySlugAsync("palaces", It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.CreateAsync(new CreateCategoryRequest { Name = "Palaces", Slug = "palaces" });

        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateAsync_InvalidSlug_ReturnsError()
    {
        var result = await _sut.CreateAsync(new CreateCategoryRequest { Name = "Bad", Slug = "Invalid Slug!!" });
        Assert.False(result.Success);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsCreatedCategory()
    {
        var result = await _sut.CreateAsync(new CreateCategoryRequest { Name = "Temples", Slug = "temples", Description = "Historic temples" });

        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("temples", result.Data!.Slug);
        _repo.Verify(r => r.AddAsync(It.IsAny<HeritageCategory>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ActiveCategory_SoftDeletes()
    {
        var category = new HeritageCategory { Id = 5, Name = "Forts", Slug = "forts", IsActive = true };
        _repo.Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(category);

        var result = await _sut.DeleteAsync(5);

        Assert.True(result.Success);
        Assert.False(category.IsActive);
        _repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
