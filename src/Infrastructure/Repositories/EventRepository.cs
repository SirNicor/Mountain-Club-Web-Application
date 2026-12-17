#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Dapper;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;
using Domain.Entities.Events;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class EventRepository : RepositoryBase, IEventRepository
{
    private const string Columns = @"
        e.id, e.title, e.description, e.program, e.preparation, e.cancellation_policy,
        e.event_type_id, e.difficulty_level_id, e.location_id,
        e.event_date, e.end_date, e.registration_deadline,
        e.max_participants, e.current_participants, e.instructor_id,
        e.status_id, e.is_published, e.is_cancelled, e.created_at, e.created_by_user_id,
        e.updated_at, e.updated_by_user_id, e.price, e.cancellation_reason";

    private const string Joins = @"
        FROM public.event e
        JOIN public.event_type et ON et.id = e.event_type_id
        JOIN public.difficulty_level dl ON dl.id = e.difficulty_level_id
        JOIN public.location l ON l.id = e.location_id
        JOIN public.event_status es ON es.id = e.status_id
        JOIN public.users u ON u.id = e.instructor_id";

    private readonly IClock _clock;
    private readonly ISortFieldValidator<EventSortField> _sortValidator;

    public EventRepository(IDbSession session, IClock clock, ISortFieldValidator<EventSortField> sortValidator)
        : base(session)
    {
        _clock = clock;
        _sortValidator = sortValidator;
    }

    public async Task<Event?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} {Joins} WHERE e.id = @id;";
        return await QueryFirstAsync<Event>(sql, new { id }, ct);
    }

    public async Task<Event?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} {Joins} WHERE e.id = @id;";
        return await QueryFirstAsync<Event>(sql, new { id }, ct);
    }

    public async Task<IReadOnlyList<Event>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var list = ids.Distinct().ToList();
        if (list.Count == 0) return Array.Empty<Event>();
        var ps = new Dapper.DynamicParameters();
        var parts = new List<string>(list.Count);
        for (var i = 0; i < list.Count; i++) { ps.Add($"p{i}", list[i]); parts.Add($"@p{i}"); }
        var sql = $"SELECT {Columns} {Joins} WHERE e.id IN ({string.Join(",", parts)});";
        return await QueryListAsync<Event>(sql, ps, ct);
    }

    public async Task<PagedResult<Event>> GetPagedAsync(EventFilter filter, CancellationToken ct = default)
    {
        var (where, parameters) = BuildWhere(filter, null);
        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = new StringBuilder($"SELECT {Columns}, COUNT(*) OVER()::int AS total_count {Joins}");
        sql.Append('\n').Append(where)
           .Append($"\nORDER BY {column} {direction}, e.id ASC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<EventRow>(sql.ToString(), parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<Event>(rows, total, filter.Page, filter.PageSize);
    }

    public Task<PagedResult<Event>> GetUpcomingAsync(PagedRequest request, CancellationToken ct = default) =>
        GetPagedAsync(new EventFilter
        {
            Page = request.Page,
            PageSize = request.PageSize,
            OnlyPublished = true,
            DateFrom = _clock.UtcNow,
            SortBy = EventSortField.EventDate,
            Direction = SortDirection.Asc
        }, ct);

    public Task<PagedResult<Event>> GetPastAsync(PagedRequest request, CancellationToken ct = default) =>
        GetPagedAsync(new EventFilter
        {
            Page = request.Page,
            PageSize = request.PageSize,
            OnlyPublished = true,
            DateTo = _clock.UtcNow,
            SortBy = EventSortField.EventDate,
            Direction = SortDirection.Desc
        }, ct);

    public async Task<IReadOnlyList<Event>> GetByInstructorIdAsync(int instructorId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} {Joins} WHERE e.instructor_id = @instructorId ORDER BY e.event_date DESC;";
        return await QueryListAsync<Event>(sql, new { instructorId }, ct);
    }

    public async Task<PagedResult<Event>> GetForUserAsync(int userId, EventPeriod period, PagedRequest request, CancellationToken ct = default)
    {
        var filter = new EventFilter
        {
            Page = request.Page,
            PageSize = request.PageSize,
            OnlyPublished = true,
            DateFrom = period == EventPeriod.Upcoming ? _clock.UtcNow : null,
            DateTo = period == EventPeriod.Past ? _clock.UtcNow : null,
            SortBy = EventSortField.EventDate,
            Direction = period == EventPeriod.Past ? SortDirection.Desc : SortDirection.Asc
        };

        var (where, parameters) = BuildWhere(filter, userId);
        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = new StringBuilder($@"
            SELECT {Columns}, COUNT(*) OVER()::int AS total_count
            FROM public.event e
            JOIN public.event_registration er ON er.event_id = e.id AND er.user_id = @UserId
            JOIN public.event_type et ON et.id = e.event_type_id
            JOIN public.difficulty_level dl ON dl.id = e.difficulty_level_id
            JOIN public.location l ON l.id = e.location_id
            JOIN public.event_status es ON es.id = e.status_id
            JOIN public.users u ON u.id = e.instructor_id");
        sql.Append('\n').Append(where)
           .Append($"\nORDER BY {column} {direction}, e.id ASC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<EventRow>(sql.ToString(), parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<Event>(rows, total, request.Page, request.PageSize);
    }

    public async Task<int> CreateAsync(Event eventEntity, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.event
                (title, description, program, preparation, cancellation_policy,
                 event_type_id, difficulty_level_id, location_id,
                 event_date, end_date, registration_deadline,
                 max_participants, current_participants, instructor_id,
                 status_id, is_published, is_cancelled, created_at, created_by_user_id, price)
            VALUES
                (@Title, @Description, @Program, @Preparation, @CancellationPolicy,
                 @EventTypeId, @DifficultyLevelId, @LocationId,
                 @EventDate, @EndDate, @RegistrationDeadline,
                 @MaxParticipants, @CurrentParticipants, @InstructorId,
                 @StatusId, @IsPublished, @IsCancelled, @CreatedAt, @CreatedByUserId, @Price)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, eventEntity, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateAsync(Event eventEntity, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event
            SET title = @Title, description = @Description, program = @Program,
                preparation = @Preparation, cancellation_policy = @CancellationPolicy,
                event_type_id = @EventTypeId, difficulty_level_id = @DifficultyLevelId,
                location_id = @LocationId, event_date = @EventDate, end_date = @EndDate,
                registration_deadline = @RegistrationDeadline, max_participants = @MaxParticipants,
                instructor_id = @InstructorId, status_id = @StatusId, price = @Price,
                updated_at = now(), updated_by_user_id = @UpdatedByUserId
            WHERE id = @Id;";
        try { return await ExecuteAsync(sql, eventEntity, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.event WHERE id = @id;";
        try { return await ExecuteAsync(sql, new { id }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetStatusAsync(int eventId, int statusId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.event SET status_id = @statusId, updated_at = now() WHERE id = @eventId;";
        try { return await ExecuteAsync(sql, new { eventId, statusId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetPublishedAsync(int eventId, bool isPublished, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.event SET is_published = @isPublished, updated_at = now() WHERE id = @eventId;";
        try { return await ExecuteAsync(sql, new { eventId, isPublished }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> CancelAsync(int eventId, string reason, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event
            SET is_cancelled = true, cancellation_reason = @reason, updated_at = now()
            WHERE id = @eventId AND is_cancelled = false;";
        try { return await ExecuteAsync(sql, new { eventId, reason }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> TryIncrementParticipantsAsync(int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event
            SET current_participants = current_participants + 1
            WHERE id = @eventId AND current_participants < max_participants AND is_cancelled = false;";
        try { return await ExecuteAsync(sql, new { eventId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> TryDecrementParticipantsAsync(int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event
            SET current_participants = current_participants - 1
            WHERE id = @eventId AND current_participants > 0;";
        try { return await ExecuteAsync(sql, new { eventId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    private static (string Where, DynamicParameters Parameters) BuildWhere(EventFilter f, int? userId)
    {
        var clauses = new List<string>();
        var p = new DynamicParameters();
        p.Add("PageSize", f.PageSize);
        p.Add("Offset", f.Offset);

        if (userId is int uid)
        {
            p.Add("UserId", uid);
        }

        if (f.EventTypeId is int et) { clauses.Add("e.event_type_id = @EventTypeId"); p.Add("EventTypeId", et); }
        if (f.DifficultyLevelId is int dl) { clauses.Add("e.difficulty_level_id = @DifficultyLevelId"); p.Add("DifficultyLevelId", dl); }
        if (f.StatusId is int st) { clauses.Add("e.status_id = @StatusId"); p.Add("StatusId", st); }
        if (f.LocationId is int loc) { clauses.Add("e.location_id = @LocationId"); p.Add("LocationId", loc); }
        if (f.DateFrom is DateTime df) { clauses.Add("e.event_date >= @DateFrom"); p.Add("DateFrom", df); }
        if (f.DateTo is DateTime dt) { clauses.Add("e.event_date <= @DateTo"); p.Add("DateTo", dt); }
        if (f.OnlyPublished == true) { clauses.Add("e.is_published = true"); clauses.Add("e.is_cancelled = false"); }

        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            clauses.Add("(e.title ILIKE @Search OR e.description ILIKE @Search)");
            p.Add("Search", $"%{f.Search}%");
        }

        if (f.TagIds is { Count: > 0 })
        {
            clauses.Add("EXISTS (SELECT 1 FROM public.event_tag etg WHERE etg.event_id = e.id AND etg.tag_id = ANY(string_to_array(@TagIds, ',')::int[]))");
            p.Add("TagIds", string.Join(",", f.TagIds));
        }

        return (clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : string.Empty, p);
    }

    private sealed class EventRow : Event
    {
        public int TotalCount { get; set; }
    }
}