#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;
using Domain.Entities.Events;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class EventRegistrationRepository : RepositoryBase, IEventRegistrationRepository
{
    public EventRegistrationRepository(IDbSession session) : base(session) { }

    public async Task<EventRegistration?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, user_id, event_id, registration_date, status_id,
                   payment_date, confirmed_at, confirmed_by_user_id,
                   payment_amount, payment_status, emergency_contact_name,
                   emergency_contact_phone, medical_notes, additional_info,
                   attended_at, marked_by_user_id
            FROM public.event_registration
            WHERE id = @id;";

        return await QueryFirstAsync<EventRegistration>(sql, new { id }, ct);
    }

    public async Task<EventRegistration?> GetByUserAndEventAsync(int userId, int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, user_id, event_id, registration_date, status_id,
                   payment_date, confirmed_at, confirmed_by_user_id,
                   payment_amount, payment_status, emergency_contact_name,
                   emergency_contact_phone, medical_notes, additional_info,
                   attended_at, marked_by_user_id
            FROM public.event_registration
            WHERE user_id = @userId AND event_id = @eventId;";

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
                 emergency_contact_name, emergency_contact_phone, medical_notes, additional_info,
                 registration_date)
            VALUES
                (@UserId, @EventId, @StatusId, @PaymentAmount, @PaymentStatus,
                 @EmergencyContactName, @EmergencyContactPhone, @MedicalNotes, @AdditionalInfo,
                 @RegistrationDate)
            RETURNING id;";

        try
        {
            return await ScalarAsync<int>(sql, registration, ct)
                   ?? throw new Domain.Exceptions.BusinessException("Failed to create registration.");
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public async Task<bool> SetStatusAsync(int registrationId, int statusId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.event_registration SET status_id = @statusId WHERE id = @registrationId;";

        try
        {
            var affected = await ExecuteAsync(sql, new { registrationId, statusId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public async Task<bool> MarkAttendanceAsync(int registrationId, string statusCode, DateTime attendedAt, int markedByUserId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event_registration
            SET status_id = (SELECT id FROM public.registration_status WHERE code = @statusCode),
                attended_at = @attendedAt,
                marked_by_user_id = @markedByUserId
            WHERE id = @registrationId;";

        try
        {
            var affected = await ExecuteAsync(sql, new { registrationId, statusCode, attendedAt, markedByUserId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public Task<PagedResult<EventRegistration>> GetByEventPagedAsync(int eventId, RegistrationFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<PagedResult<EventRegistration>> GetByUserPagedAsync(int userId, RegistrationFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public async Task<int> CountConfirmedAsync(int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT COUNT(*) FROM public.event_registration
            WHERE event_id = @eventId
              AND status_id = (SELECT id FROM public.registration_status WHERE code = 'Confirmed');";

        return await ScalarAsync<int>(sql, new { eventId }, ct);
    }
}