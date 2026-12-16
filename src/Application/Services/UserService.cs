#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Identity;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Common;
using Domain.Constants;
using Domain.Entities.Audit;
using Domain.Entities.Identity;
using Domain.Exceptions;

namespace Application.Services;

public sealed class UserService : IUserService
{
    private const int IpColumnLength = 50;
    private const int UserAgentColumnLength = 500;

    private readonly IUserRepository _userRepository;
    private readonly IUserRoleRepository _userRoleRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly IPersonalAccountRepository _personalAccountRepository;
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public UserService(
        IUserRepository userRepository,
        IUserRoleRepository userRoleRepository,
        IRoleRepository roleRepository,
        IPersonalAccountRepository personalAccountRepository,
        IAuditLogRepository auditLogRepository,
        IUnitOfWork unitOfWork,
        IClock clock)
    {
        _userRepository = userRepository;
        _userRoleRepository = userRoleRepository;
        _roleRepository = roleRepository;
        _personalAccountRepository = personalAccountRepository;
        _auditLogRepository = auditLogRepository;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    public async Task<PagedResult<AdminUserDto>> GetPagedAsync(UserFilter filter, CancellationToken ct = default)
    {
        var page = await _userRepository.GetPagedAsync(filter, ct);
        var items = new List<AdminUserDto>(page.Items.Count);
        foreach (var user in page.Items)
        {
            items.Add(await BuildAdminDtoAsync(user, ct));
        }
        return new PagedResult<AdminUserDto>(items, page.TotalCount, page.Page, page.PageSize);
    }

    public async Task<AdminUserDto?> GetByIdAsync(int userId, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(userId, ct);
        if (user is null) return null;
        return await BuildAdminDtoAsync(user, ct);
    }

    public async Task UpdateAsync(int userId, AdminUpdateUserRequest request, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            user.Login = request.Login;
            user.Email = request.Email;
            user.Phone = request.Phone;

            var updated = await _userRepository.UpdateAsync(user, ct);
            if (!updated) throw new ConcurrencyException();

            await WriteAuditAsync(actorUserId, userId, "update", ipAddress, userAgent, null, null, ct);
        }, ct);
    }

    public async Task BlockAsync(int userId, int actorUserId, string? reason, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            EnsureNotSelf(userId, actorUserId);

            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            if (user.IsBlocked) return;

            if (await IsLastActiveAdminAsync(user, ct))
                throw new BusinessException("Нельзя заблокировать последнего активного администратора.");

            var updated = await _userRepository.SetBlockedAsync(userId, true, reason, ct);
            if (!updated) throw new ConcurrencyException();

            await WriteAuditAsync(actorUserId, userId, "block", ipAddress, userAgent, null, reason, ct);
        }, ct);
    }

    public async Task UnblockAsync(int userId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            EnsureNotSelf(userId, actorUserId);

            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            if (!user.IsBlocked) return;

            var updated = await _userRepository.SetBlockedAsync(userId, false, null, ct);
            if (!updated) throw new ConcurrencyException();

            await WriteAuditAsync(actorUserId, userId, "unblock", ipAddress, userAgent, null, null, ct);
        }, ct);
    }

    public async Task ConfirmEmailAsync(int userId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            if (user.IsEmailConfirmed) return;

            var updated = await _userRepository.SetEmailConfirmedAsync(userId, ct);
            if (!updated) throw new ConcurrencyException();

            await WriteAuditAsync(actorUserId, userId, "confirm_email", ipAddress, userAgent, null, null, ct);
        }, ct);
    }

    public async Task GrantRoleAsync(int userId, int roleId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            EnsureNotSelf(userId, actorUserId);

            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            var role = await _roleRepository.GetByIdAsync(roleId, ct)
                       ?? throw new NotFoundException("Role", roleId);

            if (!role.IsActive)
                throw new BusinessException("Нельзя выдать неактивную роль.");

            if (string.Equals(role.Code, RbacRoles.Admin, StringComparison.Ordinal) && (user.IsBlocked || !user.IsApproved))
                throw new BusinessException("Роль Admin можно выдать только активному подтверждённому пользователю.");

            var assigned = await _userRoleRepository.AssignAsync(userId, roleId, ct);
            if (!assigned) return;

            await WriteAuditAsync(actorUserId, userId, "grant_role", ipAddress, userAgent, null, role.Code, ct);
        }, ct);
    }

    public async Task RevokeRoleAsync(int userId, int roleId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            EnsureNotSelf(userId, actorUserId);

            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            var role = await _roleRepository.GetByIdAsync(roleId, ct)
                       ?? throw new NotFoundException("Role", roleId);

            if (string.Equals(role.Code, RbacRoles.Admin, StringComparison.Ordinal) && await IsLastActiveAdminAsync(user, ct))
                throw new BusinessException("Нельзя снять роль Admin у последнего активного администратора.");

            var revoked = await _userRoleRepository.RevokeAsync(userId, roleId, ct);
            if (!revoked) return;

            await WriteAuditAsync(actorUserId, userId, "revoke_role", ipAddress, userAgent, role.Code, null, ct);
        }, ct);
    }

    public async Task SetRolesAsync(int userId, IReadOnlyList<int> roleIds, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default)
    {
        await _unitOfWork.ExecuteAsync(async ct =>
        {
            EnsureNotSelf(userId, actorUserId);

            var user = await _userRepository.GetByIdAsync(userId, ct)
                       ?? throw new NotFoundException("User", userId);

            if (roleIds.Count == 0)
                throw new BusinessException("Необходима хотя бы одна роль.");

            var newRoles = new List<Domain.Entities.Rbac.Role>(roleIds.Count);
            foreach (var roleId in roleIds)
            {
                var role = await _roleRepository.GetByIdAsync(roleId, ct)
                           ?? throw new NotFoundException("Role", roleId);
                if (!role.IsActive)
                    throw new BusinessException("Нельзя назначить неактивную роль: " + role.Code);
                newRoles.Add(role);
            }

            var newCodes = new HashSet<string>(StringComparer.Ordinal);
            foreach (var role in newRoles) newCodes.Add(role.Code);

            if (newCodes.Contains(RbacRoles.Admin) && (user.IsBlocked || !user.IsApproved))
                throw new BusinessException("Роль Admin можно назначить только активному подтверждённому пользователю.");

            var currentRoleIds = new HashSet<int>();
            foreach (var userRole in await _userRoleRepository.GetByUserIdAsync(userId, ct))
                currentRoleIds.Add(userRole.RoleId);

            var toAdd = newRoles.Where(r => !currentRoleIds.Contains(r.Id)).ToList();
            var toRemove = currentRoleIds.Where(id => !newRoles.Any(r => r.Id == id)).ToList();

            if (toRemove.Count > 0 && await IsLastActiveAdminAsync(user, ct))
            {
                var stillAdmin = false;
                foreach (var role in newRoles)
                {
                    if (string.Equals(role.Code, RbacRoles.Admin, StringComparison.Ordinal)) stillAdmin = true;
                }
                if (!stillAdmin)
                    throw new BusinessException("Нельзя лишить роли Admin последнего активного администратора.");
            }

            foreach (var role in toAdd) await _userRoleRepository.AssignAsync(userId, role.Id, ct);
            foreach (var roleId in toRemove) await _userRoleRepository.RevokeAsync(userId, roleId, ct);

            var summary = string.Join(",", newCodes.OrderBy(c => c, StringComparer.Ordinal));
            await WriteAuditAsync(actorUserId, userId, "set_roles", ipAddress, userAgent, null, summary, ct);
        }, ct);
    }

    private async Task<AdminUserDto> BuildAdminDtoAsync(User user, CancellationToken ct)
    {
        var account = await _personalAccountRepository.GetByUserIdAsync(user.Id, ct);
        var roles = await _userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, ct);
        return new AdminUserDto(
            user.Id, user.Login, user.Email, user.Phone,
            account?.FirstName, account?.LastName,
            roles, user.IsBlocked, user.IsEmailConfirmed, user.IsApproved,
            user.CreatedAt, user.LastLoginAt);
    }

    private async Task<bool> IsLastActiveAdminAsync(User user, CancellationToken ct)
    {
        if (user.IsBlocked || !user.IsApproved) return false;

        var codes = await _userRoleRepository.GetRoleCodesByUserIdAsync(user.Id, ct);
        var isAdmin = false;
        foreach (var code in codes)
        {
            if (string.Equals(code, RbacRoles.Admin, StringComparison.Ordinal)) isAdmin = true;
        }
        if (!isAdmin) return false;

        var activeAdmins = await _userRoleRepository.CountActiveUsersWithRoleCodeAsync(RbacRoles.Admin, ct);
        return activeAdmins <= 1;
    }

    private static void EnsureNotSelf(int userId, int actorUserId)
    {
        if (userId == actorUserId)
            throw new BusinessException("Нельзя выполнить это действие над собственной учётной записью.");
    }

    private async Task WriteAuditAsync(
        int actorUserId,
        int targetUserId,
        string action,
        string? ipAddress,
        string? userAgent,
        string? oldValues,
        string? newValues,
        CancellationToken ct)
    {
        await _auditLogRepository.CreateAsync(new AuditLog
        {
            UserId = actorUserId,
            EntityId = targetUserId,
            Action = action,
            EntityType = "User",
            OldValues = oldValues,
            NewValues = newValues,
            CreatedAt = _clock.UtcNow,
            IpAddress = Truncate(ipAddress, IpColumnLength),
            UserAgent = Truncate(userAgent, UserAgentColumnLength)
        }, ct);
    }

    private static string? Truncate(string? value, int maxLength) =>
        value is null || value.Length <= maxLength ? value : value[..maxLength];
}