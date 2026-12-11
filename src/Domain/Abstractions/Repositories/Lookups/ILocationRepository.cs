#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface ILocationRepository
{
    Task<Location?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<IReadOnlyList<Location>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<Location>> GetWithCoordinatesAsync(CancellationToken ct = default);

    Task<int> CreateAsync(Location location, CancellationToken ct = default);

    Task<bool> UpdateAsync(Location location, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}