#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Entities.Rbac;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class RolePermissionRepository : RepositoryBase, IRolePermissionRepository
{
    public RolePermissionRepository(IDbSession session) : base(session) { }

    public async Task<bool> HasPermissionAsync(int userId, string pageKey, string activityKey, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT EXISTS(
                SELECT 1 FROM public.role_permission rp
                JOIN public.user_role ur ON ur.role_id = rp.role_id
                JOIN public.access_page ap ON ap.id = rp.access_page_id
                JOIN public.access_activity aa ON aa.id = rp.access_activity_id
                WHERE ur.user_id = @userId
                  AND ur.is_active = true
                  AND rp.is_active = true
                  AND ap.page_key = @pageKey
                  AND aa.activity_key = @activityKey
            );";

        return await ScalarAsync<bool>(sql, new { userId, pageKey, activityKey }, ct);
    }

    public async Task<bool> HasPermissionByRoleCodeAsync(string roleCode, string pageKey, string activityKey, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT EXISTS(
                SELECT 1 FROM public.role_permission rp
                JOIN public.role r ON r.id = rp.role_id
                JOIN public.access_page ap ON ap.id = rp.access_page_id
                JOIN public.access_activity aa ON aa.id = rp.access_activity_id
                WHERE r.code = @roleCode
                  AND r.is_active = true
                  AND rp.is_active = true
                  AND ap.page_key = @pageKey
                  AND aa.activity_key = @activityKey
            );";

        return await ScalarAsync<bool>(sql, new { roleCode, pageKey, activityKey }, ct);
    }

    public Task<IReadOnlyList<RolePermission>> GetByRoleIdAsync(int roleId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<IReadOnlyList<RolePermission>> GetEffectiveByUserIdAsync(int userId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task ReplaceForRoleAsync(int roleId, IEnumerable<RolePermission> permissions, CancellationToken ct = default) =>
        throw new NotImplementedException();
}