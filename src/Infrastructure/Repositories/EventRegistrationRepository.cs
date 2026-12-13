using System;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Domain.Abstractions.Repositories.Events;
using Domain.Entities.Events;
using Infrastructure.Abstractions;
using Infrastructure.Data;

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
                   emergency_contact_phone, medical_notes, additional_info
            FROM public.event_registration
            WHERE id = @id;";
        return await Session.Connection.QueryFirstOrDefaultAsync<EventRegistration>(
            new CommandDefinition(sql, new { id }, cancellationToken: ct));
    }

    public async Task<EventRegistration?> GetByUserAndEventAsync(int userId, int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, user_id, event_id, registration_date, status_id,
                   payment_date, confirmed_at, confirmed_by_user_id,
                   payment_amount, payment_status, emergency_contact_name,
                   emergency_contact_phone, medical_notes, additional_info
            FROM public.event_registration
            WHERE user_id = @userId AND event_id = @eventId;";
        return await Session.Connection.QueryFirstOrDefaultAsync<EventRegistration>(
            new CommandDefinition(sql, new { userId, eventId }, cancellationToken: ct));
    }

    public async Task<bool> ExistsAsync(int userId, int eventId, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.event_registration WHERE user_id = @userId AND event_id = @eventId);";
        return await Session.Connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { userId, eventId }, cancellationToken: ct));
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
        return await Session.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, registration, cancellationToken: ct));
    }

    public async Task<bool> SetStatusAsync(int registrationId, int statusId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.event_registration SET status_id = @statusId WHERE id = @registrationId;";
        var affected = await Session.Connection.ExecuteAsync(
            new CommandDefinition(sql, new { registrationId, statusId }, cancellationToken: ct));
        return affected > 0;
    }

    public async Task<bool> MarkAttendanceAsync(int registrationId, DateTime attendedAt, int markedByUserId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event_registration
            SET attended_at = @attendedAt, marked_by_user_id = @markedByUserId
            WHERE id = @registrationId;";
        var affected = await Session.Connection.ExecuteAsync(
            new CommandDefinition(sql, new { registrationId, attendedAt, markedByUserId }, cancellationToken: ct));
        return affected > 0;
    }

    public Task<Domain.Common.PagedResult<EventRegistration>> GetByEventPagedAsync(int eventId, RegistrationFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<Domain.Common.PagedResult<EventRegistration>> GetByUserPagedAsync(int userId, RegistrationFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public async Task<int> CountConfirmedAsync(int eventId, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT COUNT(*) FROM public.event_registration
            WHERE event_id = @eventId
              AND status_id = (SELECT id FROM public.registration_status WHERE code = 'Confirmed');";
        return await Session.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, new { eventId }, cancellationToken: ct));
    }
}
