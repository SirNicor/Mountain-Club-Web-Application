#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface ISportCategoryRepository
{
    Task<IReadOnlyList<SportCategory>> GetAllAsync(CancellationToken ct = default);
}