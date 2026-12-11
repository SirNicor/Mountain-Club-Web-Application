#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Rbac;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IRoleRepository
{
    Task<Role?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Role?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<Role>> GetAllAsync(CancellationToken ct = default);
}