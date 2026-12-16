#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Events;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;

namespace Application.Abstractions.Services;

public interface IEquipmentService
{
    Task<EquipmentDto?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PagedResult<EquipmentDto>> GetPagedAsync(EquipmentFilter filter, CancellationToken ct = default);

    Task<IReadOnlyList<EventEquipmentDto>> GetEventEquipmentAsync(int eventId, CancellationToken ct = default);

    Task<EquipmentDto> CreateAsync(CreateEquipmentRequest request, CancellationToken ct = default);

    Task<bool> UpdateAsync(int equipmentId, UpdateEquipmentRequest request, CancellationToken ct = default);

    Task<bool> SetActiveAsync(int equipmentId, bool isActive, CancellationToken ct = default);

    Task<bool> ReserveAsync(ReserveEquipmentRequest request, CancellationToken ct = default);

    Task<bool> ReleaseAsync(ReleaseEquipmentRequest request, CancellationToken ct = default);

    Task<bool> IssueAsync(IssueEquipmentRequest request, CancellationToken ct = default);

    Task<bool> ReturnAsync(ReturnEquipmentRequest request, CancellationToken ct = default);
}