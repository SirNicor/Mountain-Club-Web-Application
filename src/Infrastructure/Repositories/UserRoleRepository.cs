using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Domain.Abstractions.Repositories.Rbac;
using Domain.Entities.Rbac;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class UserRoleRepository : RepositoryBase, IUserRoleRepository
{
    public UserRoleRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<UserRole>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.user_role WHERE user_id = @userId AND is_active = true;";
        var result = await Session.Connection.QueryAsync<UserRole>(
            new CommandDefinition(sql, new { userId }, cancellationToken: ct));
        return result as IReadOnlyList<UserRole> ?? new List<UserRole>(result);
    }

    public Task<IReadOnlyList<UserRole>> GetByRoleIdAsync(int roleId, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<bool> ExistsAsync(int userId, int roleId, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public async Task<bool> AssignAsync(int userId, int roleId, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.user_role (user_id, role_id, assigned_at, is_active)
            VALUES (@userId, @roleId, NOW(), true)
            ON CONFLICT (user_id, role_id) DO NOTHING;";
        var affected = await Session.Connection.ExecuteAsync(
            new CommandDefinition(sql, new { userId, roleId }, cancellationToken: ct));
        return affected > 0;
    }

    public Task<bool> RevokeAsync(int userId, int roleId, CancellationToken ct = default) =>
        throw new System.NotImplementedException();
}
