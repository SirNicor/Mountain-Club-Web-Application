using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEquipmentRepository
{
    Task<Equipment?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<Equipment>> GetPagedAsync(EquipmentFilter filter, CancellationToken ct = default);
    Task<IReadOnlyList<Equipment>> GetAllActiveAsync(CancellationToken ct = default);
    Task<int> CreateAsync(Equipment equipment, CancellationToken ct = default);
    Task<bool> UpdateAsync(Equipment equipment, CancellationToken ct = default);
    Task<bool> ChangeAvailabilityAsync(int equipmentId, int delta, CancellationToken ct = default);
    Task<IReadOnlyList<Equipment>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<bool> SetActiveAsync(int equipmentId, bool isActive, CancellationToken ct = default);
}
