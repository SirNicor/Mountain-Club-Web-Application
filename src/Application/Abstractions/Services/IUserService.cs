#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Identity;
using Domain.Abstractions.Repositories.Identity;
using Domain.Common;

namespace Application.Abstractions.Services;

public interface IUserService
{
    Task<PagedResult<AdminUserDto>> GetPagedAsync(UserFilter filter, CancellationToken ct = default);

    Task<AdminUserDto?> GetByIdAsync(int userId, CancellationToken ct = default);

    Task UpdateAsync(int userId, AdminUpdateUserRequest request, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task BlockAsync(int userId, int actorUserId, string? reason, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task UnblockAsync(int userId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task ConfirmEmailAsync(int userId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task GrantRoleAsync(int userId, int roleId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task RevokeRoleAsync(int userId, int roleId, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default);

    Task SetRolesAsync(int userId, IReadOnlyList<int> roleIds, int actorUserId, string? ipAddress, string? userAgent, CancellationToken ct = default);
}