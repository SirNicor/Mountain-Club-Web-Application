#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;
using Domain.Entities.Events;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class EventRepository : RepositoryBase, IEventRepository
{
    public EventRepository(IDbSession session) : base(session) { }

    public async Task<Event?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, title, description, program, preparation, cancellation_policy,
                   event_type_id, difficulty_level_id, location_id,
                   event_date, end_date, registration_deadline,
                   max_participants, current_participants, instructor_id,
                   status_id, is_published, is_cancelled, created_at, created_by_user_id,
                   updated_at, updated_by_user_id, price, cancellation_reason
            FROM public.event
            WHERE id = @id;";

        return await QueryFirstAsync<Event>(sql, new { id }, ct);
    }

    public async Task<bool> TryIncrementParticipantsAsync(int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event
            SET current_participants = current_participants + 1
            WHERE id = @eventId
              AND current_participants < max_participants
              AND is_cancelled = false;";

        try
        {
            var affected = await ExecuteAsync(sql, new { eventId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public async Task<bool> TryDecrementParticipantsAsync(int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event
            SET current_participants = current_participants - 1
            WHERE id = @eventId AND current_participants > 0;";

        try
        {
            var affected = await ExecuteAsync(sql, new { eventId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public Task<Event?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default) =>
        GetByIdAsync(id, ct);

    public Task<PagedResult<Event>> GetPagedAsync(EventFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<Event>> GetUpcomingAsync(PagedRequest request, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<Event>> GetPastAsync(PagedRequest request, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<IReadOnlyList<Event>> GetByInstructorIdAsync(int instructorId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<Event>> GetForUserAsync(int userId, EventPeriod period, PagedRequest request, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<int> CreateAsync(Event eventEntity, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> UpdateAsync(Event eventEntity, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> SetStatusAsync(int eventId, int statusId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> SetPublishedAsync(int eventId, bool isPublished, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> CancelAsync(int eventId, string reason, CancellationToken ct = default) =>
        throw new NotImplementedException();
}