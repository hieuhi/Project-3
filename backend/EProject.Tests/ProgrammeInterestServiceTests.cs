using EProject.Application.Abstractions.Email;
using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Notifications;
using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Users;
using EProject.Application.Authentication;
using EProject.Application.Interactions;
using EProject.Domain.Entities;
using Moq;

namespace EProject.Tests;

public class ProgrammeInterestServiceTests
{
    private readonly Mock<IProgrammeInterestRepository> _repo = new();
    private readonly Mock<IProgrammeRepository> _programmeRepo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly ProgrammeInterestService _sut;

    public ProgrammeInterestServiceTests()
    {
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 1, IsActive = true, EmailVerified = true });
        _sut = new ProgrammeInterestService(_repo.Object, _programmeRepo.Object, _userRepo.Object);
    }

    [Fact]
    public async Task RegisterAsync_ProgrammeNotFound_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Programme?)null);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 99, PhoneNumber = "0123456789" });

        Assert.False(result.Success);
        Assert.Equal("Programme does not exist.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_InactiveProgramme_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Hidden", IsActive = false, StartDate = DateTime.UtcNow.AddDays(5) });

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.False(result.Success);
        Assert.Equal("This programme is not available for registration.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_UnverifiedEmail_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Upcoming", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5) });
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 2, IsActive = true, EmailVerified = false });

        var result = await _sut.RegisterAsync(2, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.False(result.Success);
        Assert.Contains("verify your email", result.Error);
    }

    [Theory]
    [InlineData("")]
    [InlineData("abc12345")]
    [InlineData("12345")]
    public async Task RegisterAsync_InvalidPhoneNumber_ReturnsError(string phone)
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Upcoming", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5) });

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = phone });

        Assert.False(result.Success);
        Assert.Contains("valid phone number", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_MessageWithLink_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Upcoming", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5) });

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest
        {
            ProgrammeId = 1,
            PhoneNumber = "0123456789",
            Message = "Check https://evil.example"
        });

        Assert.False(result.Success);
        Assert.Contains("Links", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_PastProgramme_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Old", IsActive = true, StartDate = DateTime.UtcNow.AddDays(-1) });

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.False(result.Success);
        Assert.Equal("This programme has already started or ended and cannot be registered for.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_MaxParticipantsReached_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Full", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5), MaxParticipants = 10 });
        _repo.Setup(r => r.CountApprovedByProgrammeIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(10);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.False(result.Success);
        Assert.Equal("The programme has reached its maximum number of participants.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_UnderageUser_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "18+", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5), MinAge = 18 });
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User
            {
                Id = 1,
                IsActive = true,
                EmailVerified = true,
                Profile = new UserProfile { DateOfBirth = DateTime.Today.AddYears(-15) }
            });

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.False(result.Success);
        Assert.Equal("You must be at least 18 years old to join this programme.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateRegistration_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Upcoming", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5), MaxParticipants = 50 });
        _repo.Setup(r => r.CountApprovedByProgrammeIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(5);
        _repo.Setup(r => r.ExistsAsync(1, 1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.False(result.Success);
        Assert.Equal("You have already registered for this programme.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_Succeeds()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Upcoming", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5), MaxParticipants = 50 });
        _repo.Setup(r => r.CountApprovedByProgrammeIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(5);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.True(result.Success);
        Assert.Null(result.Error);
        _repo.Verify(r => r.AddAsync(It.IsAny<ProgrammeInterest>(), It.IsAny<CancellationToken>()), Times.Once);
        _repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_Success_CreatesNotificationAndSendsConfirmationEmail()
    {
        var notifRepo = new Mock<IUserNotificationRepository>();
        var emailSvc = new Mock<IEmailService>();
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 1, Username = "alice", Email = "alice@example.com", IsActive = true, EmailVerified = true });
        _programmeRepo.Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme
            {
                Id = 2,
                Title = "Lantern Walk <VIP>",
                Slug = "lantern-walk",
                Location = "Hoi An",
                IsActive = true,
                IsFree = true,
                StartDate = DateTime.UtcNow.AddDays(10),
                MaxParticipants = 20
            });
        _repo.Setup(r => r.CountApprovedByProgrammeIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(3);

        var sut = new ProgrammeInterestService(
            _repo.Object,
            _programmeRepo.Object,
            _userRepo.Object,
            notifRepo.Object,
            emailSvc.Object,
            new AccountSecurityOptions("https://client.example.com"));

        var result = await sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 2, PhoneNumber = "0123456789" });

        Assert.True(result.Success);
        notifRepo.Verify(n => n.AddAsync(
            It.Is<UserNotification>(x => x.UserId == 1 && x.Type == "EventRegistration" && x.LinkUrl == "/events/lantern-walk" && !x.IsRead),
            It.IsAny<CancellationToken>()), Times.Once);
        emailSvc.Verify(e => e.SendAsync(
            "alice@example.com",
            It.Is<string>(s => s.Contains("Lantern Walk")),
            It.Is<string>(b => b.Contains("Lantern Walk &lt;VIP&gt;") && b.Contains("https://client.example.com/events/lantern-walk")),
            true,
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_EmailFailure_StillSucceeds()
    {
        var notifRepo = new Mock<IUserNotificationRepository>();
        var emailSvc = new Mock<IEmailService>();
        emailSvc.Setup(e => e.SendAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("SMTP down"));

        _userRepo.Setup(r => r.GetByIdWithProfileAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = 1, Username = "alice", Email = "alice@example.com", IsActive = true, EmailVerified = true });
        _programmeRepo.Setup(r => r.GetByIdAsync(3, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 3, Title = "Tour", Slug = "tour", IsActive = true, StartDate = DateTime.UtcNow.AddDays(5), MaxParticipants = 20 });

        var sut = new ProgrammeInterestService(_repo.Object, _programmeRepo.Object, _userRepo.Object, notifRepo.Object, emailSvc.Object);

        var result = await sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 3, PhoneNumber = "0123456789" });

        Assert.True(result.Success);
        notifRepo.Verify(n => n.AddAsync(It.IsAny<UserNotification>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
