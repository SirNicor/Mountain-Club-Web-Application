#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Rbac;

public interface IRolePermissionRepository
{
    Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(int roleId, CancellationToken ct = default);

    Task<IReadOnlyList<RolePermission>> GetEffectiveByUserIdAsync(int userId, CancellationToken ct = default);

    Task<bool> HasPermissionAsync(int userId, string pageKey, string activityKey, CancellationToken ct = default);

    Task<bool> HasPermissionByRoleCodeAsync(string roleCode, string pageKey, string activityKey, CancellationToken ct = default);

    Task ReplaceForRoleAsync(int roleId, IEnumerable<RolePermission> permissions, CancellationToken ct = default);
}