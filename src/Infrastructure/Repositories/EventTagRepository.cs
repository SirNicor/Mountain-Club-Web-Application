#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Tagging;
using Domain.Entities.Tagging;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class EventTagRepository : RepositoryBase, IEventTagRepository
{
    public EventTagRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<EventTag>> GetByEventIdAsync(int eventId, CancellationToken ct = default)
    {
        const string sql = "SELECT event_id, tag_id FROM public.event_tag WHERE event_id = @eventId;";
        return await QueryListAsync<EventTag>(sql, new { eventId }, ct);
    }

    public async Task SetTagsAsync(int eventId, IEnumerable<int> tagIds, CancellationToken ct = default)
    {
        try
        {
            await ExecuteAsync("DELETE FROM public.event_tag WHERE event_id = @eventId;", new { eventId }, ct);

            foreach (var tagId in tagIds)
            {
                const string sql = @"
                    INSERT INTO public.event_tag (event_id, tag_id)
                    VALUES (@eventId, @tagId)
                    ON CONFLICT (event_id, tag_id) DO NOTHING;";
                await ExecuteAsync(sql, new { eventId, tagId }, ct);
            }
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }
}