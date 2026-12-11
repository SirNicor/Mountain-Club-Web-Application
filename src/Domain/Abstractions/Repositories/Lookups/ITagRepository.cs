#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Lookups;

namespace Domain.Abstractions.Repositories.Lookups;

public interface ITagRepository
{
    Task<Tag?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Tag?> GetBySlugAsync(string slug, CancellationToken ct = default);

    Task<IReadOnlyList<Tag>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);

    Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken ct = default);

    Task<int> CreateAsync(Tag tag, CancellationToken ct = default);

    Task<bool> UpdateAsync(Tag tag, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}