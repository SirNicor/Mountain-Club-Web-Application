using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Contracts.Events;
using Application.Mapping;
using Application.Services;
using Domain.Abstractions.Repositories.Events;
using Domain.Entities.Events;
using Domain.Exceptions;
using Moq;
using Xunit;

namespace MountainClub.UnitTests;

public class EquipmentServiceTests
{
    private const int EventId = 100;
    private const int EquipmentId = 7;

    private readonly Mock<IEquipmentRepository> _equipmentRepo = new();
    private readonly Mock<IEventEquipmentRepository> _eventEquipmentRepo = new();
    private readonly EquipmentService _sut;

    public EquipmentServiceTests()
    {
        _sut = new EquipmentService(
            _equipmentRepo.Object,
            _eventEquipmentRepo.Object,
            new FakeUnitOfWork(),
            new EquipmentMapper());
    }

    // ---------- ReserveAsync ----------

    [Fact]
    public async Task ReserveAsync_ActiveWithStock_DecrementsAndUpsertsPlan()
    {
        SetupEquipment(isActive: true);
        _equipmentRepo.Setup(r => r.ChangeAvailabilityAsync(EquipmentId, -2, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.ReserveAsync(new ReserveEquipmentRequest(EventId, EquipmentId, 2));

        Assert.True(result);
        _equipmentRepo.Verify(r => r.ChangeAvailabilityAsync(EquipmentId, -2, It.IsAny<CancellationToken>()), Times.Once);
        _eventEquipmentRepo.Verify(r => r.UpsertAsync(It.Is<EventEquipment>(x =>
            x.EventId == EventId &&
            x.EquipmentId == EquipmentId &&
            x.RequiredCount == 2 &&
            x.IssuedCount == 0 &&
            x.ReturnedCount == 0), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReserveAsync_LastItemRace_OneSucceedsOneFails()
    {
        SetupEquipment(isActive: true);
        _equipmentRepo.SetupSequence(r => r.ChangeAvailabilityAsync(EquipmentId, -1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);

        var first = await _sut.ReserveAsync(new ReserveEquipmentRequest(EventId, EquipmentId, 1));
        Assert.True(first);

        await Assert.ThrowsAsync<ConcurrencyException>(() =>
            _sut.ReserveAsync(new ReserveEquipmentRequest(EventId, EquipmentId, 1)));

        _eventEquipmentRepo.Verify(r => r.UpsertAsync(It.IsAny<EventEquipment>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReserveAsync_NoStock_ThrowsConcurrencyAndNoUpsert()
    {
        SetupEquipment(isActive: true);
        _equipmentRepo.Setup(r => r.ChangeAvailabilityAsync(EquipmentId, -1, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<ConcurrencyException>(() =>
            _sut.ReserveAsync(new ReserveEquipmentRequest(EventId, EquipmentId, 1)));

        _eventEquipmentRepo.Verify(r => r.UpsertAsync(It.IsAny<EventEquipment>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReserveAsync_InactiveEquipment_ThrowsBusinessException()
    {
        SetupEquipment(isActive: false);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.ReserveAsync(new ReserveEquipmentRequest(EventId, EquipmentId, 1)));

        _equipmentRepo.Verify(r => r.ChangeAvailabilityAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReserveAsync_EquipmentNotFound_ThrowsNotFoundException()
    {
        _equipmentRepo.Setup(r => r.GetByIdAsync(EquipmentId, It.IsAny<CancellationToken>())).ReturnsAsync((Equipment?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.ReserveAsync(new ReserveEquipmentRequest(EventId, EquipmentId, 1)));
    }

    // ---------- ReleaseAsync ----------

    [Fact]
    public async Task ReleaseAsync_FullWithoutIssued_DeletesPlanAndRestoresAvailability()
    {
        SetupRow(required: 3, issued: 0);
        _equipmentRepo.Setup(r => r.ChangeAvailabilityAsync(EquipmentId, 3, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.ReleaseAsync(new ReleaseEquipmentRequest(EventId, EquipmentId, 3));

        Assert.True(result);
        _eventEquipmentRepo.Verify(r => r.DeleteAsync(EventId, EquipmentId, It.IsAny<CancellationToken>()), Times.Once);
        _eventEquipmentRepo.Verify(r => r.ChangeRequiredAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _equipmentRepo.Verify(r => r.ChangeAvailabilityAsync(EquipmentId, 3, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReleaseAsync_Partial_DecrementsRequiredAndRestoresAvailability()
    {
        SetupRow(required: 5, issued: 2);
        _eventEquipmentRepo.Setup(r => r.ChangeRequiredAsync(EventId, EquipmentId, -2, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _equipmentRepo.Setup(r => r.ChangeAvailabilityAsync(EquipmentId, 2, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.ReleaseAsync(new ReleaseEquipmentRequest(EventId, EquipmentId, 2));

        Assert.True(result);
        _eventEquipmentRepo.Verify(r => r.ChangeRequiredAsync(EventId, EquipmentId, -2, It.IsAny<CancellationToken>()), Times.Once);
        _eventEquipmentRepo.Verify(r => r.DeleteAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
        _equipmentRepo.Verify(r => r.ChangeAvailabilityAsync(EquipmentId, 2, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReleaseAsync_MoreThanReservedWithoutIssue_ThrowsBusinessException()
    {
        SetupRow(required: 3, issued: 1);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.ReleaseAsync(new ReleaseEquipmentRequest(EventId, EquipmentId, 3)));

        _equipmentRepo.Verify(r => r.ChangeAvailabilityAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReleaseAsync_RowNotFound_ThrowsNotFoundException()
    {
        _eventEquipmentRepo.Setup(r => r.GetByEventAndEquipmentAsync(EventId, EquipmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((EventEquipment?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.ReleaseAsync(new ReleaseEquipmentRequest(EventId, EquipmentId, 1)));
    }

    // ---------- IssueAsync ----------

    [Fact]
    public async Task IssueAsync_Valid_IncrementsIssued()
    {
        SetupRow(required: 3, issued: 0);
        _eventEquipmentRepo.Setup(r => r.UpdateIssuedReturnedAsync(EventId, EquipmentId, 2, 0, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.IssueAsync(new IssueEquipmentRequest(EventId, EquipmentId, 2));

        Assert.True(result);
        _eventEquipmentRepo.Verify(r => r.UpdateIssuedReturnedAsync(EventId, EquipmentId, 2, 0, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task IssueAsync_ExceedsPlan_ThrowsBusinessException()
    {
        SetupRow(required: 3, issued: 0);
        _eventEquipmentRepo.Setup(r => r.UpdateIssuedReturnedAsync(EventId, EquipmentId, 5, 0, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.IssueAsync(new IssueEquipmentRequest(EventId, EquipmentId, 5)));
    }

    [Fact]
    public async Task IssueAsync_RowNotFound_ThrowsNotFoundException()
    {
        _eventEquipmentRepo.Setup(r => r.GetByEventAndEquipmentAsync(EventId, EquipmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((EventEquipment?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.IssueAsync(new IssueEquipmentRequest(EventId, EquipmentId, 1)));
    }

    // ---------- ReturnAsync ----------

    [Fact]
    public async Task ReturnAsync_Valid_IncrementsReturnedAndRestoresAvailability()
    {
        SetupRow(required: 3, issued: 2);
        _eventEquipmentRepo.Setup(r => r.UpdateIssuedReturnedAsync(EventId, EquipmentId, 0, 2, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _equipmentRepo.Setup(r => r.ChangeAvailabilityAsync(EquipmentId, 2, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _sut.ReturnAsync(new ReturnEquipmentRequest(EventId, EquipmentId, 2));

        Assert.True(result);
        _eventEquipmentRepo.Verify(r => r.UpdateIssuedReturnedAsync(EventId, EquipmentId, 0, 2, It.IsAny<CancellationToken>()), Times.Once);
        _equipmentRepo.Verify(r => r.ChangeAvailabilityAsync(EquipmentId, 2, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReturnAsync_ExceedsIssued_ThrowsBusinessExceptionAndNoAvailabilityChange()
    {
        SetupRow(required: 3, issued: 1);
        _eventEquipmentRepo.Setup(r => r.UpdateIssuedReturnedAsync(EventId, EquipmentId, 0, 5, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.ReturnAsync(new ReturnEquipmentRequest(EventId, EquipmentId, 5)));

        _equipmentRepo.Verify(r => r.ChangeAvailabilityAsync(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReturnAsync_RowNotFound_ThrowsNotFoundException()
    {
        _eventEquipmentRepo.Setup(r => r.GetByEventAndEquipmentAsync(EventId, EquipmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((EventEquipment?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _sut.ReturnAsync(new ReturnEquipmentRequest(EventId, EquipmentId, 1)));
    }

    // ---------- Helpers ----------

    private void SetupEquipment(bool isActive)
    {
        _equipmentRepo.Setup(r => r.GetByIdAsync(EquipmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Equipment
            {
                Id = EquipmentId,
                Name = "Rope",
                Category = "Ropes",
                Description = "Dynamic rope",
                Condition = "Good",
                TotalCount = 5,
                AvailableCount = 3,
                IsActive = isActive
            });
    }

    private void SetupRow(int required, int issued)
    {
        _eventEquipmentRepo.Setup(r => r.GetByEventAndEquipmentAsync(EventId, EquipmentId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new EventEquipment
            {
                EventId = EventId,
                EquipmentId = EquipmentId,
                RequiredCount = required,
                IssuedCount = issued,
                ReturnedCount = 0
            });
    }

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken ct = default)
            => action(ct);

        public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken ct = default)
            => action(ct);
    }
}