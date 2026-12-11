#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Tagging;

namespace Domain.Abstractions.Repositories.Tagging;

public interface IEventTagRepository
{
    Task<IReadOnlyList<EventTag>> GetByEventIdAsync(int eventId, CancellationToken ct = default);

    Task SetTagsAsync(int eventId, IEnumerable<int> tagIds, CancellationToken ct = default);
}