using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Exceptions;

namespace Infrastructure.Security;

public sealed class RbacPermissionChecker : IPermissionChecker
{
    private readonly ICurrentUserAccessor _currentUser;
    private readonly IRolePermissionRepository _rolePermissionRepository;

    public RbacPermissionChecker(ICurrentUserAccessor currentUser, IRolePermissionRepository rolePermissionRepository)
    {
        _currentUser = currentUser;
        _rolePermissionRepository = rolePermissionRepository;
    }

    public Task<bool> HasPermissionAsync(string pageKey, string activityKey, CancellationToken ct = default)
    {
        if (!_currentUser.IsAuthenticated || _currentUser.UserId is null)
            return Task.FromResult(false);
        return HasPermissionAsync(_currentUser.UserId.Value, pageKey, activityKey, ct);
    }

    public async Task<bool> HasPermissionAsync(int userId, string pageKey, string activityKey, CancellationToken ct = default) =>
        await _rolePermissionRepository.HasPermissionAsync(userId, pageKey, activityKey, ct);

    public async Task EnsureAsync(string pageKey, string activityKey, CancellationToken ct = default)
    {
        if (!await HasPermissionAsync(pageKey, activityKey, ct))
            throw new PermissionDeniedException(pageKey, activityKey);
    }
}
