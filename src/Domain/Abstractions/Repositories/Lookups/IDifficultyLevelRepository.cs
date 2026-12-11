#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface IDifficultyLevelRepository
{
    Task<DifficultyLevel?>GetByIdAsync(int id, CancellationToken ct = default);

    Task<DifficultyLevel?> GetByCodeAsync(string code, CancellationToken ct = default);

    Task<IReadOnlyList<DifficultyLevel>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<DifficultyLevel>> GetOrderedAsync(CancellationToken ct = default);
}