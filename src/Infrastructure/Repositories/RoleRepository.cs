#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Rbac;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class RoleRepository : RepositoryBase, IRoleRepository
{
    public RoleRepository(IDbSession session) : base(session) { }

    public async Task<Role?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.role WHERE id = @id;";
        return await QueryFirstAsync<Role>(sql, new { id }, ct);
    }

    public async Task<Role?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.role WHERE code = @code;";
        return await QueryFirstAsync<Role>(sql, new { code }, ct);
    }

    public async Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.role ORDER BY access_level DESC;";
        return await QueryListAsync<Role>(sql, null, ct);
    }
}