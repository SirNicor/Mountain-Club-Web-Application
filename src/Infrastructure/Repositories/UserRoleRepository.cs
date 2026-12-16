#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Entities.Rbac;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class UserRoleRepository : RepositoryBase, IUserRoleRepository
{
    public UserRoleRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<UserRole>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.user_role WHERE user_id = @userId AND is_active = true;";
        return await QueryListAsync<UserRole>(sql, new { userId }, ct);
    }

    public async Task<IReadOnlyList<UserRole>> GetByRoleIdAsync(int roleId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.user_role WHERE role_id = @roleId AND is_active = true;";
        return await QueryListAsync<UserRole>(sql, new { roleId }, ct);
    }

    public async Task<bool> ExistsAsync(int userId, int roleId, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.user_role WHERE user_id = @userId AND role_id = @roleId AND is_active = true);";
        return await ScalarAsync<bool>(sql, new { userId, roleId }, ct);
    }

    public async Task<IReadOnlyList<string>> GetRoleCodesByUserIdAsync(int userId, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT r.code
            FROM public.user_role ur
            JOIN public.role r ON r.id = ur.role_id
            WHERE ur.user_id = @userId
              AND ur.is_active = true
              AND r.is_active = true;";
        return await QueryListAsync<string>(sql, new { userId }, ct);
    }

    public async Task<int> CountActiveUsersWithRoleCodeAsync(string roleCode, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT COUNT(DISTINCT ur.user_id)
            FROM public.user_role ur
            JOIN public.role r ON r.id = ur.role_id
            JOIN public.users u ON u.id = ur.user_id
            WHERE r.code = @roleCode
              AND ur.is_active = true
              AND r.is_active = true
              AND u.is_blocked = false
              AND u.is_approved = true;";
        return await ScalarAsync<int>(sql, new { roleCode }, ct);
    }

    public async Task<bool> AssignAsync(int userId, int roleId, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.user_role (user_id, role_id, assigned_at, is_active)
            VALUES (@userId, @roleId, NOW(), true)
            ON CONFLICT (user_id, role_id) DO UPDATE SET
                is_active = true, assigned_at = NOW()
            WHERE user_role.is_active = false;";
        try { return await ExecuteAsync(sql, new { userId, roleId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> RevokeAsync(int userId, int roleId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.user_role
            SET is_active = false
            WHERE user_id = @userId AND role_id = @roleId AND is_active = true;";
        try { return await ExecuteAsync(sql, new { userId, roleId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }
}