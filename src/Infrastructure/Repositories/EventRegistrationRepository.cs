#nullable enable
using System;
using System.Collections.Generic;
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

public sealed class EventRegistrationRepository : RepositoryBase, IEventRegistrationRepository
{
    private const string Columns = @"
        er.id, er.user_id, er.event_id, er.registration_date, er.status_id, er.payment_date,
        er.confirmed_at, er.confirmed_by_user_id, er.payment_amount, er.payment_status,
        er.emergency_contact_name, er.emergency_contact_phone, er.medical_notes, er.additional_info,
        er.attended_at, er.marked_by_user_id";

    private readonly ISortFieldValidator<RegistrationSortField> _sortValidator;

    public EventRegistrationRepository(IDbSession session, ISortFieldValidator<RegistrationSortField> sortValidator)
        : base(session)
    {
        _sortValidator = sortValidator;
    }

    public async Task<EventRegistration?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_registration er WHERE er.id = @id;";
        return await QueryFirstAsync<EventRegistration>(sql, new { id }, ct);
    }

    public async Task<EventRegistration?> GetByUserAndEventAsync(int userId, int eventId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_registration er WHERE er.user_id = @userId AND er.event_id = @eventId;";
        return await QueryFirstAsync<EventRegistration>(sql, new { userId, eventId }, ct);
    }

    public async Task<bool> ExistsAsync(int userId, int eventId, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.event_registration WHERE user_id = @userId AND event_id = @eventId);";
        return await ScalarAsync<bool>(sql, new { userId, eventId }, ct);
    }

    public async Task<int> CreateAsync(EventRegistration registration, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.event_registration
                (user_id, event_id, status_id, payment_amount, payment_status,
                 emergency_contact_name, emergency_contact_phone, medical_notes, additional_info, registration_date)
            VALUES
                (@UserId, @EventId, @StatusId, @PaymentAmount, @PaymentStatus,
                 @EmergencyContactName, @EmergencyContactPhone, @MedicalNotes, @AdditionalInfo, @RegistrationDate)
            RETURNING id;";
        try { return await ScalarAsync<int>(sql, registration, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetStatusAsync(int registrationId, int statusId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.event_registration SET status_id = @statusId WHERE id = @registrationId;";
        try { return await ExecuteAsync(sql, new { registrationId, statusId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetStatusConfirmedAsync(int registrationId, int statusId, int confirmedByUserId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event_registration
            SET status_id = @statusId, confirmed_at = now(), confirmed_by_user_id = @confirmedByUserId
            WHERE id = @registrationId;";
        try { return await ExecuteAsync(sql, new { registrationId, statusId, confirmedByUserId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> MarkAttendanceAsync(int registrationId, string statusCode, DateTime attendedAt, int markedByUserId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event_registration
            SET status_id = (SELECT id FROM public.registration_status WHERE code = @statusCode),
                attended_at = @attendedAt, marked_by_user_id = @markedByUserId
            WHERE id = @registrationId;";
        try { return await ExecuteAsync(sql, new { registrationId, statusCode, attendedAt, markedByUserId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<int> MarkAttendanceBulkAsync(int eventId, string statusCode, DateTime attendedAt, int markedByUserId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event_registration
            SET status_id = (SELECT id FROM public.registration_status WHERE code = @statusCode),
                attended_at = @attendedAt, marked_by_user_id = @markedByUserId
            WHERE event_id = @eventId
              AND status_id = (SELECT id FROM public.registration_status WHERE code = 'Confirmed');";
        try { return await ExecuteAsync(sql, new { eventId, statusCode, attendedAt, markedByUserId }, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<IReadOnlyList<EventRegistration>> GetConfirmedByEventAsync(int eventId, CancellationToken ct = default)
    {
        var sql = $@"
            SELECT {Columns}
            FROM public.event_registration er
            JOIN public.registration_status rs ON rs.id = er.status_id
            WHERE er.event_id = @eventId AND rs.code = 'Confirmed';";
        return await QueryListAsync<EventRegistration>(sql, new { eventId }, ct);
    }

    public Task<PagedResult<EventRegistration>> GetByEventPagedAsync(int eventId, RegistrationFilter filter, CancellationToken ct = default) =>
        QueryPagedAsync("er.event_id = @ScopeId", eventId, filter, ct);

    public Task<PagedResult<EventRegistration>> GetByUserPagedAsync(int userId, RegistrationFilter filter, CancellationToken ct = default) =>
        QueryPagedAsync("er.user_id = @ScopeId", userId, filter, ct);

    public Task<int> CountConfirmedAsync(int eventId, CancellationToken ct = default) =>
        CountByStatusAsync(eventId, "Confirmed", ct);

    public async Task<int> CountByStatusAsync(int eventId, string statusCode, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT COUNT(*) FROM public.event_registration er
            JOIN public.registration_status rs ON rs.id = er.status_id
            WHERE er.event_id = @eventId AND rs.code = @statusCode;";
        return await ScalarAsync<int>(sql, new { eventId, statusCode }, ct);
    }

    private async Task<PagedResult<EventRegistration>> QueryPagedAsync(string scopeClause, int scopeId, RegistrationFilter filter, CancellationToken ct)
    {
        var clauses = new List<string> { scopeClause };
        var p = new DynamicParameters();
        p.Add("ScopeId", scopeId);
        p.Add("PageSize", filter.PageSize);
        p.Add("Offset", filter.Offset);

        if (filter.StatusId is int st) { clauses.Add("er.status_id = @StatusId"); p.Add("StatusId", st); }
        if (filter.DateFrom is DateTime df) { clauses.Add("er.registration_date >= @DateFrom"); p.Add("DateFrom", df); }
        if (filter.DateTo is DateTime dt) { clauses.Add("er.registration_date <= @DateTo"); p.Add("DateTo", dt); }

        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = new StringBuilder($@"
            SELECT {Columns}, COUNT(*) OVER()::int AS total_count
            FROM public.event_registration er
            JOIN public.users u ON u.id = er.user_id
            JOIN public.registration_status rs ON rs.id = er.status_id");
        sql.Append("\nWHERE ").Append(string.Join(" AND ", clauses))
           .Append($"\nORDER BY {column} {direction}, er.id ASC\nLIMIT @PageSize OFFSET @Offset;");

        var rows = await QueryListAsync<RegistrationRow>(sql.ToString(), p, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<EventRegistration>(rows, total, filter.Page, filter.PageSize);
    }

    private sealed class RegistrationRow : EventRegistration
    {
        public int TotalCount { get; set; }
    }
}