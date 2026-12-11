#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IEventStatusRepository
{
    Task<EventStatus?>GetByIdAsync(int id, CancellationToken ct = default);

    Task<EventStatus?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<EventStatus>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<EventStatus>> GetOrderedAsync(CancellationToken ct = default);
}