using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Services;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Entities.Audit;
using Domain.Entities.Identity;
using Domain.Entities.Rbac;
using Domain.Exceptions;
using Moq;
using Xunit;

namespace Unit.Tests;

public class UserServiceTests
{
    private readonly Mock<IUserRepository> _userRepoMock = new();
    private readonly Mock<IUserRoleRepository> _userRoleRepoMock = new();
    private readonly Mock<IRoleRepository> _roleRepoMock = new();
    private readonly Mock<IPersonalAccountRepository> _personalRepoMock = new();
    private readonly Mock<IAuditLogRepository> _auditRepoMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IClock> _clockMock = new();
    private readonly UserService _sut;

    public UserServiceTests()
    {
        _unitOfWorkMock
            .Setup(u => u.ExecuteAsync(It.IsAny<Func<CancellationToken, Task>>(), It.IsAny<CancellationToken>()))
            .Returns<Func<CancellationToken, Task>, CancellationToken>((func, ct) => func(ct));

        _clockMock
            .Setup(c => c.UtcNow)
            .Returns(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        _auditRepoMock
            .Setup(r => r.CreateAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        _sut = new UserService(
            _userRepoMock.Object,
            _userRoleRepoMock.Object,
            _roleRepoMock.Object,
            _personalRepoMock.Object,
            _auditRepoMock.Object,
            _unitOfWorkMock.Object,
            _clockMock.Object);
    }

    [Fact]
    public async Task BlockAsync_SelfBlock_ThrowsBusinessException()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.BlockAsync(1, 1, null, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task BlockAsync_LastActiveAdmin_ThrowsBusinessException()
    {
        var user = new User { Id = 2, IsBlocked = false, IsApproved = true };
        _userRepoMock
            .Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _userRoleRepoMock
            .Setup(r => r.GetRoleCodesByUserIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<string> { "Admin" });
        _userRoleRepoMock
            .Setup(r => r.CountActiveUsersWithRoleCodeAsync("Admin", It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.BlockAsync(2, 1, null, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task BlockAsync_NonAdmin_Succeeds()
    {
        var user = new User { Id = 2, IsBlocked = false, IsApproved = true };
        _userRepoMock
            .Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _userRoleRepoMock
            .Setup(r => r.GetRoleCodesByUserIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<string> { "Member" });
        _userRepoMock
            .Setup(r => r.SetBlockedAsync(2, true, "reason", It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await _sut.BlockAsync(2, 1, "reason", null, null, CancellationToken.None);

        _userRepoMock.Verify(
            r => r.SetBlockedAsync(2, true, "reason", It.IsAny<CancellationToken>()),
            Times.Once);
        _auditRepoMock.Verify(
            r => r.CreateAsync(It.IsAny<AuditLog>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task UnblockAsync_SelfUnblock_ThrowsBusinessException()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.UnblockAsync(1, 1, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task GrantRoleAsync_SelfGrant_ThrowsBusinessException()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.GrantRoleAsync(1, 1, 1, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task GrantRoleAsync_InactiveRole_ThrowsBusinessException()
    {
        var user = new User { Id = 2, IsBlocked = false, IsApproved = true };
        var role = new Role { Id = 1, Code = "Member", Name = "Member", Description = "Member", IsActive = false };
        _userRepoMock
            .Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _roleRepoMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.GrantRoleAsync(2, 1, 1, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task GrantRoleAsync_AdminRoleToBlockedUser_ThrowsBusinessException()
    {
        var user = new User { Id = 2, IsBlocked = true, IsApproved = true };
        var role = new Role { Id = 1, Code = "Admin", Name = "Admin", Description = "Admin", IsActive = true };
        _userRepoMock
            .Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _roleRepoMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.GrantRoleAsync(2, 1, 1, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task GrantRoleAsync_AdminRoleToUnapprovedUser_ThrowsBusinessException()
    {
        var user = new User { Id = 2, IsBlocked = false, IsApproved = false };
        var role = new Role { Id = 1, Code = "Admin", Name = "Admin", Description = "Admin", IsActive = true };
        _userRepoMock
            .Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _roleRepoMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.GrantRoleAsync(2, 1, 1, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task GrantRoleAsync_ValidNonAdminRole_Succeeds()
    {
        var user = new User { Id = 2, IsBlocked = false, IsApproved = true };
        var role = new Role { Id = 1, Code = "Member", Name = "Member", Description = "Member", IsActive = true };
        _userRepoMock
            .Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _roleRepoMock
            .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(role);
        _userRoleRepoMock
            .Setup(r => r.AssignAsync(2, 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        await _sut.GrantRoleAsync(2, 1, 1, null, null, CancellationToken.None);

        _userRoleRepoMock.Verify(
            r => r.AssignAsync(2, 1, It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task RevokeRoleAsync_SelfRevoke_ThrowsBusinessException()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.RevokeRoleAsync(1, 1, 1, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task SetRolesAsync_SelfChange_ThrowsBusinessException()
    {
        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.SetRolesAsync(1, new List<int> { 1 }, 1, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task SetRolesAsync_EmptyRoles_ThrowsBusinessException()
    {
        var user = new User { Id = 2, IsBlocked = false, IsApproved = true };
        _userRepoMock
            .Setup(r => r.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        await Assert.ThrowsAsync<BusinessException>(() =>
            _sut.SetRolesAsync(2, new List<int>(), 1, null, null, CancellationToken.None));
    }
}