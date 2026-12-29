using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Notifications;
using EProject.Application.Abstractions.Queries;
using EProject.Application.Abstractions.Users;
using EProject.Application.Authentication;
using EProject.Application.Queries;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class QueryServiceTests
{
    private readonly Mock<IQueryRepository> _repo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly QueryService _sut;

    public QueryServiceTests()
    {
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 1, IsActive = true, EmailVerified = true });
        _sut = new QueryService(_repo.Object, _userRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_UnverifiedEmail_ReturnsError()
    {
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 2, IsActive = true, EmailVerified = false });

        var req = new CreateQueryRequest { Subject = "Heritage Site Information", Message = "What are the opening hours on weekends?" };
        var result = await _sut.CreateAsync(2, req);

        Assert.False(result.Success);
        Assert.Contains("verify your email", result.Error);
    }

    [Fact]
    public async Task CreateAsync_InvalidTopic_ReturnsError()
    {
        var req = new CreateQueryRequest { Subject = "Random Spam Topic", Message = "What are the opening hours on weekends?" };
        var result = await _sut.CreateAsync(1, req);

        Assert.False(result.Success);
        Assert.Contains("valid heritage or event topic", result.Error);
    }

    [Fact]
    public async Task CreateAsync_ContainsUrl_ReturnsError()
    {
        var req = new CreateQueryRequest { Subject = "Heritage Site Information", Message = "Visit https://evil.example for cheap tickets" };
        var result = await _sut.CreateAsync(1, req);

        Assert.False(result.Success);
        Assert.Contains("Links", result.Error);
    }

    [Fact]
    public async Task CreateAsync_MaxOpenQueriesReached_ReturnsError()
    {
        _repo.Setup(r => r.CountOpenByUserIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(5);

        var req = new CreateQueryRequest { Subject = "Heritage Site Information", Message = "What are the opening hours on weekends?" };
        var result = await _sut.CreateAsync(1, req);

        Assert.False(result.Success);
        Assert.Contains("5 pending questions", result.Error);
    }

    [Fact]
    public async Task CreateAsync_RecentDuplicate_ReturnsError()
    {
        _repo.Setup(r => r.HasRecentDuplicateAsync(1, It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var req = new CreateQueryRequest { Subject = "Heritage Site Information", Message = "What are the opening hours on weekends?" };
        var result = await _sut.CreateAsync(1, req);

        Assert.False(result.Success);
        Assert.Contains("recently submitted", result.Error);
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

    [Fact]
    public async Task GetPendingCountAsync_ReturnsRepositoryCount()
    {
        _repo.Setup(r => r.CountPendingAsync(It.IsAny<CancellationToken>())).ReturnsAsync(4);
        var count = await _sut.GetPendingCountAsync();
        Assert.Equal(4, count);
    }

    [Fact]
    public async Task ReplyAsync_CreatesNotificationAndSendsHtmlEncodedEmail()
    {
        var notifRepo = new Mock<IUserNotificationRepository>();
        var emailSvc = new Mock<IEmailService>();
        var sut = new QueryService(
            _repo.Object,
            _userRepo.Object,
            notifRepo.Object,
            emailSvc.Object,
            new AccountSecurityOptions("https://client.example.com"));

        _repo.Setup(r => r.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Query
            {
                Id = 10,
                UserId = 1,
                Subject = "Heritage Site Information",
                Message = "Open on Sundays?",
                User = new User { Id = 1, Username = "alice", Email = "alice@example.com" }
            });

        var result = await sut.ReplyAsync(10, 99, new ReplyQueryRequest { ResponseText = "Yes, <b>open</b> 8am-5pm." });

        Assert.True(result.Success);
        notifRepo.Verify(n => n.AddAsync(
            It.Is<UserNotification>(x => x.UserId == 1 && x.Type == "QueryReply" && x.LinkUrl == "/profile" && !x.IsRead),
            It.IsAny<CancellationToken>()), Times.Once);
        emailSvc.Verify(e => e.SendAsync(
            "alice@example.com",
            It.Is<string>(s => s.Contains("Heritage Site Information")),
            It.Is<string>(b => b.Contains("&lt;b&gt;open&lt;/b&gt;") && b.Contains("https://client.example.com/profile")),
            true,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReplyAsync_EmailFailure_StillSucceedsAndKeepsNotification()
    {
        var notifRepo = new Mock<IUserNotificationRepository>();
        var emailSvc = new Mock<IEmailService>();
        emailSvc.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("SMTP down"));

        var sut = new QueryService(_repo.Object, _userRepo.Object, notifRepo.Object, emailSvc.Object);
        _repo.Setup(r => r.GetByIdAsync(11, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Query
            {
                Id = 11,
                UserId = 1,
                Subject = "Visiting & Accessibility",
                Message = "Is parking free?",
                User = new User { Id = 1, Username = "alice", Email = "alice@example.com" }
            });

        var result = await sut.ReplyAsync(11, 99, new ReplyQueryRequest { ResponseText = "Yes, parking is free." });

        Assert.True(result.Success);
        notifRepo.Verify(n => n.AddAsync(It.IsAny<UserNotification>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
