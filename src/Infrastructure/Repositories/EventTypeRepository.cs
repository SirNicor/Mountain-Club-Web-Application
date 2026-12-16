#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Lookups;
using Domain.Entities.Lookups;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class EventTypeRepository : RepositoryBase, IEventTypeRepository
{
    private const string Columns = "et.id, et.code, et.name, et.description, et.icon_url";

    public EventTypeRepository(IDbSession session) : base(session) { }

    public async Task<EventType?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_type et WHERE et.id = @id;";
        return await QueryFirstAsync<EventType>(sql, new { id }, ct);
    }

    public async Task<EventType?> GetByCodeAsync(string code, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_type et WHERE et.code = @code;";
        return await QueryFirstAsync<EventType>(sql, new { code }, ct);
    }

    public async Task<IReadOnlyList<EventType>> GetAllAsync(CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_type et ORDER BY et.name ASC, et.id ASC;";
        return await QueryListAsync<EventType>(sql, new { }, ct);
    }
}