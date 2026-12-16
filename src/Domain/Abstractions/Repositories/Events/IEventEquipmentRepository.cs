#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEventEquipmentRepository
{
    Task<IReadOnlyList<EventEquipment>> GetByEventIdAsync(int eventId, CancellationToken ct = default);

    Task<EventEquipment?> GetByEventAndEquipmentAsync(int eventId, int equipmentId, CancellationToken ct = default);

    Task UpsertAsync(EventEquipment eventEquipment, CancellationToken ct = default);

    Task<bool> ChangeRequiredAsync(int eventId, int equipmentId, int delta, CancellationToken ct = default);

    Task<bool> UpdateIssuedReturnedAsync(int eventId, int equipmentId, int issuedCount, int returnedCount, CancellationToken ct = default);

    Task<bool> DeleteAsync(int eventId, int equipmentId, CancellationToken ct = default);
}