#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Constants;
using Domain.Exceptions;

namespace Infrastructure.Security;

public sealed class RbacPermissionChecker : IPermissionChecker
{
    private readonly IRolePermissionRepository _repository;
    private readonly ICurrentUserAccessor _currentUser;

    public RbacPermissionChecker(IRolePermissionRepository repository, ICurrentUserAccessor currentUser)
    {
        _repository = repository;
        _currentUser = currentUser;
    }

    public Task<bool> HasPermissionAsync(string pageKey, string activityKey, CancellationToken ct = default) =>
        _currentUser.IsAuthenticated && _currentUser.UserId is int userId
            ? _repository.HasPermissionAsync(userId, pageKey, activityKey, ct)
            : HasPermissionForRoleAsync(RbacRoles.Guest, pageKey, activityKey, ct);

    public Task<bool> HasPermissionAsync(int userId, string pageKey, string activityKey, CancellationToken ct = default) =>
        _repository.HasPermissionAsync(userId, pageKey, activityKey, ct);

    public async Task EnsureAsync(string pageKey, string activityKey, CancellationToken ct = default)
    {
        if (!await HasPermissionAsync(pageKey, activityKey, ct))
            throw new PermissionDeniedException(pageKey, activityKey);
    }

    public Task<bool> HasPermissionForRoleAsync(string roleCode, string pageKey, string activityKey, CancellationToken ct = default) =>
        _repository.HasPermissionByRoleCodeAsync(roleCode, pageKey, activityKey, ct);

    public async Task EnsureForRoleAsync(string roleCode, string pageKey, string activityKey, CancellationToken ct = default)
    {
        if (!await HasPermissionForRoleAsync(roleCode, pageKey, activityKey, ct))
            throw new PermissionDeniedException(pageKey, activityKey);
    }
}