#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Rbac;

public interface IUserRoleRepository
{
    Task<IReadOnlyList<UserRole>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<IReadOnlyList<UserRole>> GetByRoleIdAsync(int roleId, CancellationToken ct = default);
    Task<bool> ExistsAsync(int userId, int roleId, CancellationToken ct = default);
    Task<bool> AssignAsync(int userId, int roleId, CancellationToken ct = default);
    Task<bool> RevokeAsync(int userId, int roleId, CancellationToken ct = default);

    Task<int> CountActiveUsersWithRoleCodeAsync(string roleCode, CancellationToken ct = default);

    // A2.13: single JOIN query returning active role codes (eliminates N+1).
    Task<IReadOnlyList<string>> GetRoleCodesByUserIdAsync(int userId, CancellationToken ct = default);
}