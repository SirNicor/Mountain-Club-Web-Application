#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Lookups;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class RegistrationStatusRepository : RepositoryBase, IRegistrationStatusRepository
{
    public RegistrationStatusRepository(IDbSession session) : base(session) { }

    public async Task<RegistrationStatus?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.registration_status WHERE id = @id;";
        return await QueryFirstAsync<RegistrationStatus>(sql, new { id }, ct);
    }

    public async Task<RegistrationStatus?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.registration_status WHERE code = @code;";
        return await QueryFirstAsync<RegistrationStatus>(sql, new { code }, ct);
    }

    public async Task<IReadOnlyList<RegistrationStatus>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.registration_status ORDER BY display_order ASC;";
        return await QueryListAsync<RegistrationStatus>(sql, null, ct);
    }

    public Task<IReadOnlyList<RegistrationStatus>> GetOrderedAsync(CancellationToken ct = default) => GetAllAsync(ct);
}