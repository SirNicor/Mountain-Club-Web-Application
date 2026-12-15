#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Lookups;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class EventStatusRepository : RepositoryBase, IEventStatusRepository
{
    public EventStatusRepository(IDbSession session) : base(session) { }

    public async Task<EventStatus?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.event_status WHERE id = @id;";
        return await QueryFirstAsync<EventStatus>(sql, new { id }, ct);
    }

    public async Task<EventStatus?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.event_status WHERE code = @code;";
        return await QueryFirstAsync<EventStatus>(sql, new { code }, ct);
    }

    public async Task<IReadOnlyList<EventStatus>> GetAllAsync(CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.event_status ORDER BY display_order ASC;";
        return await QueryListAsync<EventStatus>(sql, null, ct);
    }

    public Task<IReadOnlyList<EventStatus>> GetOrderedAsync(CancellationToken ct = default) => GetAllAsync(ct);
}