#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Lookups;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class SportCategoryRepository : RepositoryBase, ISportCategoryRepository
{
    public SportCategoryRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<SportCategory>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.sport_category ORDER BY display_order ASC, id ASC;";
        return await QueryListAsync<SportCategory>(sql, new { }, ct);
    }
}