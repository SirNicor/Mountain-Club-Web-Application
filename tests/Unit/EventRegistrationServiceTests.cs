using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Mapping;
using Application.Services;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Events;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Audit;
using Domain.Entities.Events;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Moq;
using Xunit;

namespace MountainClub.UnitTests;

public class EventRegistrationServiceTests
{
    private const int PendingId = 1;
    private const int ConfirmedId = 2;
    private const int CancelledId = 3;
    private const int RejectedId = 4;
    private const int AttendedId = 5;
    private const int NoShowId = 6;

    private const int RegistrationId = 10;
    private const int UserId = 2;
    private const int EventId = 100;
    private const int OperatorId = 1;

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

    public EventRegistrationServiceTests()
    {
        _clock.Setup(c => c.UtcNow).Returns(FixedUtc);

        SetupStatuses();

        _notificationRepo
            .Setup(r => r.CreateAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        _auditRepo
            .Setup(r => r.CreateAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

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

    // ---------- ApproveAsync ----------

    [Fact]
    public async Task ApproveAsync_FromPending_ConfirmsWithoutCounterChange()
    {
        SetupRegistration(PendingId);
        _registrationRepo
            .Setup(r => r.SetStatusConfirmedAsync(RegistrationId, ConfirmedId, OperatorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.ApproveAsync(RegistrationId, OperatorId, null);

        Assert.True(result);
        _registrationRepo.Verify(r => r.SetStatusConfirmedAsync(RegistrationId, ConfirmedId, OperatorId, It.IsAny<CancellationToken>()), Times.Once);
        _eventRepo.Verify(r => r.TryIncrementParticipantsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _eventRepo.Verify(r => r.TryDecrementParticipantsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _notificationRepo.Verify(r => r.CreateAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Once);
        _auditRepo.Verify(r => r.CreateAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ApproveAsync_AlreadyConfirmed_IsIdempotent()
    {
        SetupRegistration(ConfirmedId);

        var result = await _sut.ApproveAsync(RegistrationId, OperatorId, null);

        Assert.True(result);
        _registrationRepo.Verify(r => r.SetStatusConfirmedAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _registrationRepo.Verify(r => r.SetStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _notificationRepo.Verify(r => r.CreateAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Never);
        _auditRepo.Verify(r => r.CreateAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ApproveAsync_FromCancelled_ThrowsBusinessException()
    {
        SetupRegistration(CancelledId);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.ApproveAsync(RegistrationId, OperatorId, null));
    }

    // ---------- RejectAsync ----------

    [Fact]
    public async Task RejectAsync_FromPending_DecrementsParticipants()
    {
        SetupRegistration(PendingId);
        _eventRepo
            .Setup(r => r.TryDecrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _registrationRepo
            .Setup(r => r.SetStatusAsync(RegistrationId, RejectedId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.RejectAsync(RegistrationId, OperatorId, null);

        Assert.True(result);
        _eventRepo.Verify(r => r.TryDecrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()), Times.Once);
        _registrationRepo.Verify(r => r.SetStatusAsync(RegistrationId, RejectedId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RejectAsync_FromConfirmed_DecrementsParticipants()
    {
        SetupRegistration(ConfirmedId);
        _eventRepo
            .Setup(r => r.TryDecrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _registrationRepo
            .Setup(r => r.SetStatusAsync(RegistrationId, RejectedId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.RejectAsync(RegistrationId, OperatorId, null);

        Assert.True(result);
        _eventRepo.Verify(r => r.TryDecrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RejectAsync_AlreadyRejected_IsIdempotent()
    {
        SetupRegistration(RejectedId);

        var result = await _sut.RejectAsync(RegistrationId, OperatorId, null);

        Assert.True(result);
        _registrationRepo.Verify(r => r.SetStatusAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _eventRepo.Verify(r => r.TryDecrementParticipantsAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RejectAsync_WhenDecrementFails_ThrowsConcurrencyException()
    {
        SetupRegistration(PendingId);
        _eventRepo
            .Setup(r => r.TryDecrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        await Assert.ThrowsAsync<ConcurrencyException>(() =>
            _sut.RejectAsync(RegistrationId, OperatorId, null));
    }

    // ---------- CancelMyAsync ----------

    [Fact]
    public async Task CancelMyAsync_OwnerFromPending_DecrementsParticipants()
    {
        SetupRegistration(PendingId);
        _eventRepo
            .Setup(r => r.TryDecrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);
        _registrationRepo
            .Setup(r => r.SetStatusAsync(RegistrationId, CancelledId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.CancelMyAsync(RegistrationId, UserId, null);

        Assert.True(result);
        _eventRepo.Verify(r => r.TryDecrementParticipantsAsync(EventId, It.IsAny<CancellationToken>()), Times.Once);
        _registrationRepo.Verify(r => r.SetStatusAsync(RegistrationId, CancelledId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelMyAsync_NotOwner_ThrowsPermissionDenied()
    {
        SetupRegistration(PendingId);

        await Assert.ThrowsAsync<PermissionDeniedException>(() =>
            _sut.CancelMyAsync(RegistrationId, 999, null));
    }

    [Fact]
    public async Task CancelMyAsync_FromRejected_ThrowsBusinessException()
    {
        SetupRegistration(RejectedId);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.CancelMyAsync(RegistrationId, UserId, null));
    }

    // ---------- MarkAttendanceAsync ----------

    [Fact]
    public async Task MarkAttendanceAsync_ConfirmedToAttended_Succeeds()
    {
        SetupRegistration(ConfirmedId);
        _registrationRepo
            .Setup(r => r.MarkAttendanceAsync(RegistrationId, "Attended", It.IsAny<DateTime>(), OperatorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var result = await _sut.MarkAttendanceAsync(RegistrationId, "Attended", OperatorId, null);

        Assert.True(result);
        _registrationRepo.Verify(r => r.MarkAttendanceAsync(RegistrationId, "Attended", It.IsAny<DateTime>(), OperatorId, It.IsAny<CancellationToken>()), Times.Once);
        _notificationRepo.Verify(r => r.CreateAsync(It.IsAny<Notification>(), It.IsAny<CancellationToken>()), Times.Once);
        _auditRepo.Verify(r => r.CreateAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task MarkAttendanceAsync_FromPending_ThrowsBusinessException()
    {
        SetupRegistration(PendingId);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.MarkAttendanceAsync(RegistrationId, "Attended", OperatorId, null));
    }

    [Fact]
    public async Task MarkAttendanceAsync_AlreadyAttended_IsIdempotent()
    {
        SetupRegistration(AttendedId);

        var result = await _sut.MarkAttendanceAsync(RegistrationId, "Attended", OperatorId, null);

        Assert.True(result);
        _registrationRepo.Verify(r => r.MarkAttendanceAsync(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task MarkAttendanceAsync_InvalidCode_ThrowsBusinessException()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.MarkAttendanceAsync(RegistrationId, "Confirmed", OperatorId, null));
    }

    // ---------- Helpers ----------

    private void SetupStatuses()
    {
        var statuses = new[]
        {
            Status(PendingId, "Pending"),
            Status(ConfirmedId, "Confirmed"),
            Status(CancelledId, "Cancelled"),
            Status(RejectedId, "Rejected"),
            Status(AttendedId, "Attended"),
            Status(NoShowId, "NoShow"),
        };
        foreach (var s in statuses)
        {
            _statusRepo.Setup(r => r.GetByCodeAsync(s.Code, It.IsAny<CancellationToken>())).ReturnsAsync(s);
            _statusRepo.Setup(r => r.GetByIdAsync(s.Id, It.IsAny<CancellationToken>())).ReturnsAsync(s);
        }
    }

    private void SetupRegistration(int statusId)
    {
        _registrationRepo
            .Setup(r => r.GetByIdAsync(RegistrationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EventRegistration
            {
                Id = RegistrationId,
                UserId = UserId,
                EventId = EventId,
                StatusId = statusId
            });
    }

    private static RegistrationStatus Status(int id, string code) =>
        new() { Id = id, Code = code, Name = code };

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken ct = default)
            => action(ct);

        public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken ct = default)
            => action(ct);
    }
}