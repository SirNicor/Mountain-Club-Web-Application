using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Contracts.Events;
using Application.Mapping;
using Application.Services;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Events;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Constants;
using Domain.Entities.Audit;
using Domain.Entities.Events;
using Domain.Entities.Identity;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Moq;
using Xunit;

namespace MountainClub.UnitTests;

public class EventRegistrationServiceCreateTests
{
    private const int EventId = 100;
    private const int UserId = 2;
    private const int DifficultyId = 7;
    private const int PendingId = 1;
    private const int NewRegistrationId = 55;
    private const decimal Price = 1500.50m;

    private static readonly DateTime FixedUtc = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly Mock<IEventRepository> _eventRepo = new();
    private readonly Mock<IEventRegistrationRepository> _registrationRepo = new();
    private readonly Mock<IDifficultyLevelRepository> _difficultyRepo = new();
    private readonly Mock<IRegistrationStatusRepository> _statusRepo = new();
    private readonly Mock<IPersonalAccountRepository> _personalRepo = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<INotificationRepository> _notificationRepo = new();
    private readonly Mock<IAuditLogRepository> _auditRepo = new();
    private readonly Mock<IClock> _clock = new();
    private readonly EventRegistrationService _sut;

    public EventRegistrationServiceCreateTests()
    {
        _clock.Setup(c => c.UtcNow).Returns(FixedUtc);

        _sut = new EventRegistrationService(
            _eventRepo.Object,
            _registrationRepo.Object,
            _difficultyRepo.Object,
            _statusRepo.Object,
            _personalRepo.Object,
            _userRepo.Object,
            _notificationRepo.Object,
            _auditRepo.Object,
            new FakeUnitOfWork(),
            _clock.Object,
            new RegistrationMapper());
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_CreatesPendingRegistrationAndIncrements()
    {
        SetupHappyPath();

        var result = await _sut.CreateAsync(UserId, Request());

        Assert.NotNull(result);
        _eventRepo.Verify(r => r.TryIncrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()), Times.Once);
        _registrationRepo.Verify(r => r.CreateAsync(It.Is<EventRegistration>(x =>
            x.UserId == UserId &&
            x.EventId == EventId &&
            x.StatusId == PendingId &&
            x.PaymentAmount == Price &&
            x.PaymentStatus == BusinessRules.Registration.PaymentStatusPending &&
            x.RegistrationDate == FixedUtc &&
            x.EmergencyContactName == "Contact Name" &&
            x.EmergencyContactPhone == "+79990000000"), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_EventNotFound_ThrowsNotFoundAndNoSideEffects()
    {
        SetupHappyPath();
        _eventRepo.Setup(r => r.GetByIdAsync(EventId, It.IsAny<CancellationToken>())).ReturnsAsync((Event?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(UserId, Request()));

        _eventRepo.Verify(r => r.TryIncrementParticipantsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _registrationRepo.Verify(r => r.CreateAsync(It.IsAny<EventRegistration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NotPublished_ThrowsBusinessException()
    {
        SetupHappyPath();
        var e = ValidEvent(); e.IsPublished = false; SetupEvent(e);

        await Assert.ThrowsAsync<BusinessException>(() => _sut.CreateAsync(UserId, Request()));
        _registrationRepo.Verify(r => r.CreateAsync(It.IsAny<EventRegistration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_Cancelled_ThrowsBusinessException()
    {
        SetupHappyPath();
        var e = ValidEvent(); e.IsCancelled = true; SetupEvent(e);

        await Assert.ThrowsAsync<BusinessException>(() => _sut.CreateAsync(UserId, Request()));
    }

    [Fact]
    public async Task CreateAsync_EventAlreadyPast_ThrowsBusinessException()
    {
        SetupHappyPath();
        var e = ValidEvent(); e.EventDate = FixedUtc.AddDays(-1); SetupEvent(e);

        await Assert.ThrowsAsync<BusinessException>(() => _sut.CreateAsync(UserId, Request()));
    }

    [Fact]
    public async Task CreateAsync_RegistrationDeadlinePassed_ThrowsBusinessException()
    {
        SetupHappyPath();
        var e = ValidEvent(); e.RegistrationDeadline = FixedUtc.AddDays(-1); SetupEvent(e);

        await Assert.ThrowsAsync<BusinessException>(() => _sut.CreateAsync(UserId, Request()));
    }

    [Fact]
    public async Task CreateAsync_InsufficientExperience_ThrowsBusinessExceptionAndNoIncrement()
    {
        SetupHappyPath();
        _personalRepo.Setup(r => r.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PersonalAccount { UserId = UserId, ExperienceMonths = 1 });

        await Assert.ThrowsAsync<BusinessException>(() => _sut.CreateAsync(UserId, Request()));
        _eventRepo.Verify(r => r.TryIncrementParticipantsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_Duplicate_ThrowsDuplicateExceptionAndNoIncrement()
    {
        SetupHappyPath();
        _registrationRepo.Setup(r => r.ExistsAsync(UserId, EventId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        await Assert.ThrowsAsync<DuplicateException>(() => _sut.CreateAsync(UserId, Request()));
        _eventRepo.Verify(r => r.TryIncrementParticipantsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_NoFreeSeats_ThrowsConcurrencyExceptionAndNoCreate()
    {
        SetupHappyPath();
        _eventRepo.Setup(r => r.TryIncrementParticipantsAsync(EventId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<ConcurrencyException>(() => _sut.CreateAsync(UserId, Request()));
        _registrationRepo.Verify(r => r.CreateAsync(It.IsAny<EventRegistration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task CreateAsync_PersonalAccountNotFound_ThrowsNotFoundException()
    {
        SetupHappyPath();
        _personalRepo.Setup(r => r.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync((PersonalAccount?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(UserId, Request()));
    }

    [Fact]
    public async Task CreateAsync_DifficultyLevelNotFound_ThrowsNotFoundException()
    {
        SetupHappyPath();
        _difficultyRepo.Setup(r => r.GetByIdAsync(DifficultyId, It.IsAny<CancellationToken>())).ReturnsAsync((DifficultyLevel?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sut.CreateAsync(UserId, Request()));
    }

    [Fact]
    public async Task CreateAsync_PendingStatusNotConfigured_ThrowsBusinessException()
    {
        SetupHappyPath();
        _statusRepo.Setup(r => r.GetByCodeAsync("Pending", It.IsAny<CancellationToken>())).ReturnsAsync((RegistrationStatus?)null);

        await Assert.ThrowsAsync<BusinessException>(() => _sut.CreateAsync(UserId, Request()));
        _registrationRepo.Verify(r => r.CreateAsync(It.IsAny<EventRegistration>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- Helpers ----------

    private void SetupHappyPath()
    {
        SetupEvent(ValidEvent());
        _personalRepo.Setup(r => r.GetByUserIdAsync(UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PersonalAccount { UserId = UserId, ExperienceMonths = 12 });
        _difficultyRepo.Setup(r => r.GetByIdAsync(DifficultyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new DifficultyLevel { Id = DifficultyId, MinExperienceMonths = 6 });
        _registrationRepo.Setup(r => r.ExistsAsync(UserId, EventId, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        _eventRepo.Setup(r => r.TryIncrementParticipantsAsync(EventId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _statusRepo.Setup(r => r.GetByCodeAsync("Pending", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new RegistrationStatus { Id = PendingId, Code = "Pending", Name = "Pending" });
        _registrationRepo.Setup(r => r.CreateAsync(It.IsAny<EventRegistration>(), It.IsAny<CancellationToken>())).ReturnsAsync(NewRegistrationId);
        _userRepo.Setup(r => r.GetByIdAsync(UserId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new User { Id = UserId, Login = "member_test" });
    }

    private void SetupEvent(Event e) =>
        _eventRepo.Setup(r => r.GetByIdAsync(EventId, It.IsAny<CancellationToken>())).ReturnsAsync(e);

    private static Event ValidEvent() => new()
    {
        Id = EventId,
        Title = "Test Event",
        DifficultyLevelId = DifficultyId,
        EventDate = FixedUtc.AddDays(10),
        RegistrationDeadline = FixedUtc.AddDays(5),
        IsPublished = true,
        IsCancelled = false,
        Price = Price,
        MaxParticipants = 10,
        CurrentParticipants = 3
    };

    private static CreateRegistrationRequest Request() =>
        new(EventId, "Contact Name", "+79990000000", "notes", "info");

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken ct = default)
            => action(ct);

        public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken ct = default)
            => action(ct);
    }
}