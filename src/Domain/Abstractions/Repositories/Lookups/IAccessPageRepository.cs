#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IAccessPageRepository
{
    Task<AccessPage?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<AccessPage?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<AccessPage>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<AccessPage>> GetOrderedAsync(CancellationToken ct = default);
}