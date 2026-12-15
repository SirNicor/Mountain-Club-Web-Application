#nullable enable
using System.Threading;
using System.Threading.Tasks;

namespace Application.Abstractions.Ports;

public interface IPermissionChecker
{
    Task<bool> HasPermissionAsync(string pageKey, string activityKey, CancellationToken ct = default);

    Task<bool> HasPermissionAsync(int userId, string pageKey, string activityKey, CancellationToken ct = default);

    Task EnsureAsync(string pageKey, string activityKey, CancellationToken ct = default);

    Task<bool> HasPermissionForRoleAsync(string roleCode, string pageKey, string activityKey, CancellationToken ct = default);

    Task EnsureForRoleAsync(string roleCode, string pageKey, string activityKey, CancellationToken ct = default);
}