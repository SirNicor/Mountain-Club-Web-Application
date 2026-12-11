#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Content;

namespace Domain.Abstractions.Repositories.Content;

public interface IPageContentRepository
{
    Task<PageContent?> GetByKeyAsync(string key, CancellationToken ct = default);

    Task<IReadOnlyList<PageContent>> GetAllAsync(CancellationToken ct = default);

    Task<IReadOnlyList<PageContent>> GetPublishedAsync(CancellationToken ct = default);

    Task<int> UpsertAsync(PageContent content, CancellationToken ct = default);
}