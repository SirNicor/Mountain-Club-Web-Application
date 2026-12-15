#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Lookups;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class DifficultyLevelRepository : RepositoryBase, IDifficultyLevelRepository
{
    public DifficultyLevelRepository(IDbSession session) : base(session) { }

    public async Task<DifficultyLevel?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.difficulty_level WHERE id = @id;";
        return await QueryFirstAsync<DifficultyLevel>(sql, new { id }, ct);
    }

    public async Task<DifficultyLevel?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.difficulty_level WHERE code = @code;";
        return await QueryFirstAsync<DifficultyLevel>(sql, new { code }, ct);
    }

    public async Task<IReadOnlyList<DifficultyLevel>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.difficulty_level ORDER BY min_experience_months ASC;";
        return await QueryListAsync<DifficultyLevel>(sql, null, ct);
    }
}