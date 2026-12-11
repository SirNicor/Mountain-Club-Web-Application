#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface ISportCategoryRepository
{
    Task<SportCategory?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<SportCategory?>  GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<SportCategory>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<SportCategory>> GetOrderedAsync(CancellationToken ct = default);
}