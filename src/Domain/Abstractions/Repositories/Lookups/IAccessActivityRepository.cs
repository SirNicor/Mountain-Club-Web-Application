#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IAccessActivityRepository
{
    Task<AccessActivity?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<AccessActivity?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<AccessActivity>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<AccessActivity>> GetOrderedAsync(CancellationToken ct = default);
}