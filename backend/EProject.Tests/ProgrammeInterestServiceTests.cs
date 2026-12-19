using EProject.Application.Abstractions.Interactions;
using EProject.Application.Abstractions.Programmes;
using EProject.Application.Abstractions.Users;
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
        _sut = new ProgrammeInterestService(_repo.Object, _programmeRepo.Object, _userRepo.Object);
    }

    [Fact]
    public async Task RegisterAsync_ProgrammeNotFound_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((Programme?)null);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 99 });

        Assert.False(result.Success);
        Assert.Equal("Programme does not exist.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_PastProgramme_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Old", StartDate = DateTime.UtcNow.AddDays(-1) });

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1 });

        Assert.False(result.Success);
        Assert.Equal("This programme has already started or ended and cannot be registered for.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_MaxParticipantsReached_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Full", StartDate = DateTime.UtcNow.AddDays(5), MaxParticipants = 10 });
        _repo.Setup(r => r.CountApprovedByProgrammeIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(10);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1 });

        Assert.False(result.Success);
        Assert.Equal("The programme has reached its maximum number of participants.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_UnderageUser_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "18+", StartDate = DateTime.UtcNow.AddDays(5), MinAge = 18 });
        _userRepo.Setup(r => r.GetByIdWithProfileAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User
            {
                Id = 1,
                Profile = new UserProfile { DateOfBirth = DateTime.Today.AddYears(-15) }
            });

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1 });

        Assert.False(result.Success);
        Assert.Equal("You must be at least 18 years old to join this programme.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateRegistration_ReturnsError()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Upcoming", StartDate = DateTime.UtcNow.AddDays(5), MaxParticipants = 50 });
        _repo.Setup(r => r.CountApprovedByProgrammeIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(5);
        _repo.Setup(r => r.ExistsAsync(1, 1, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1 });

        Assert.False(result.Success);
        Assert.Equal("You have already registered for this programme.", result.Error);
    }

    [Fact]
    public async Task RegisterAsync_ValidRequest_Succeeds()
    {
        _programmeRepo.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Programme { Id = 1, Title = "Upcoming", StartDate = DateTime.UtcNow.AddDays(5), MaxParticipants = 50 });
        _repo.Setup(r => r.CountApprovedByProgrammeIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(5);

        var result = await _sut.RegisterAsync(1, new CreateProgrammeInterestRequest { ProgrammeId = 1, PhoneNumber = "0123456789" });

        Assert.True(result.Success);
        Assert.Null(result.Error);
        _repo.Verify(r => r.AddAsync(It.IsAny<ProgrammeInterest>(), It.IsAny<CancellationToken>()), Times.Once);
        _repo.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
