#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IEventTypeRepository
{
    Task<EventType?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<EventType?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<EventType>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<EventType>> GetOrderedAsync(CancellationToken ct = default);
}