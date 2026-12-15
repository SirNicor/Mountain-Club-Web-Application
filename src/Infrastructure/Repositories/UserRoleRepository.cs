#nullable enable
using System;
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

    public Task<IReadOnlyList<UserRole>> GetByRoleIdAsync(int roleId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> ExistsAsync(int userId, int roleId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public async Task<bool> AssignAsync(int userId, int roleId, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.user_role (user_id, role_id, assigned_at, is_active)
            VALUES (@userId, @roleId, NOW(), true)
            ON CONFLICT (user_id, role_id) DO NOTHING;";

        try
        {
            var affected = await ExecuteAsync(sql, new { userId, roleId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public Task<bool> RevokeAsync(int userId, int roleId, CancellationToken ct = default) =>
        throw new NotImplementedException();
}