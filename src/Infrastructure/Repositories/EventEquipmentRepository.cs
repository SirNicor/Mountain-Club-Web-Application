#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Events;
using Domain.Entities.Events;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class EventEquipmentRepository : RepositoryBase, IEventEquipmentRepository
{
    private const string Columns = @"
        ee.id, ee.event_id, ee.equipment_id, ee.required_count, ee.issued_count, ee.returned_count, ee.notes";

    public EventEquipmentRepository(IDbSession session) : base(session) { }

    public async Task<IReadOnlyList<EventEquipment>> GetByEventIdAsync(int eventId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_equipment ee WHERE ee.event_id = @eventId ORDER BY ee.equipment_id ASC;";
        return await QueryListAsync<EventEquipment>(sql, new { eventId }, ct);
    }

    public async Task<EventEquipment?> GetByEventAndEquipmentAsync(int eventId, int equipmentId, CancellationToken ct = default)
    {
        var sql = $"SELECT {Columns} FROM public.event_equipment ee WHERE ee.event_id = @eventId AND ee.equipment_id = @equipmentId;";
        return await QueryFirstAsync<EventEquipment>(sql, new { eventId, equipmentId }, ct);
    }

    public async Task UpsertAsync(EventEquipment eventEquipment, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.event_equipment (event_id, equipment_id, required_count, issued_count, returned_count, notes)
            VALUES (@EventId, @EquipmentId, @RequiredCount, @IssuedCount, @ReturnedCount, @Notes)
            ON CONFLICT (event_id, equipment_id) DO UPDATE
            SET required_count = public.event_equipment.required_count + EXCLUDED.required_count,
                notes = COALESCE(EXCLUDED.notes, public.event_equipment.notes);";
        try { await ExecuteAsync(sql, eventEquipment, ct); }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> ChangeRequiredAsync(int eventId, int equipmentId, int delta, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event_equipment
            SET required_count = required_count + @delta
            WHERE event_id = @eventId AND equipment_id = @equipmentId
              AND required_count + @delta > 0
              AND required_count + @delta >= issued_count;";
        try { return await ExecuteAsync(sql, new { eventId, equipmentId, delta }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> UpdateIssuedReturnedAsync(int eventId, int equipmentId, int issuedCount, int returnedCount, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.event_equipment
            SET issued_count = issued_count + @issuedCount,
                returned_count = returned_count + @returnedCount
            WHERE event_id = @eventId AND equipment_id = @equipmentId
              AND issued_count + @issuedCount >= 0
              AND issued_count + @issuedCount <= required_count
              AND returned_count + @returnedCount >= 0
              AND returned_count + @returnedCount <= issued_count + @issuedCount;";
        try { return await ExecuteAsync(sql, new { eventId, equipmentId, issuedCount, returnedCount }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> DeleteAsync(int eventId, int equipmentId, CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.event_equipment WHERE event_id = @eventId AND equipment_id = @equipmentId;";
        try { return await ExecuteAsync(sql, new { eventId, equipmentId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }
}