using EProject.Application.Abstractions.Queries;
using EProject.Application.Queries;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class QueryServiceTests
{
    private readonly Mock<IQueryRepository> _repo = new();
    private readonly QueryService _sut;

    public QueryServiceTests()
    {
        _sut = new QueryService(_repo.Object);
    }

    [Fact]
    public async Task CreateAsync_MessageTooShort_ReturnsError()
    {
        var req = new CreateQueryRequest { Subject = "Heritage Site Information", Message = "Too short" };
        var result = await _sut.CreateAsync(1, req);
        Assert.False(result.Success);
        Assert.Contains("between 10 and 500", result.Error);
    }

    [Fact]
    public async Task CreateAsync_MessageTooLong_ReturnsError()
    {
        var req = new CreateQueryRequest { Subject = "Heritage Site Information", Message = new string('x', 501) };
        var result = await _sut.CreateAsync(1, req);
        Assert.False(result.Success);
        Assert.Contains("between 10 and 500", result.Error);
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_Succeeds()
    {
        var req = new CreateQueryRequest { Subject = "Heritage Site Information", Message = "What are the opening hours on weekends?" };
        var result = await _sut.CreateAsync(1, req);
        Assert.True(result.Success);
        _repo.Verify(r => r.AddAsync(It.IsAny<Query>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
