#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Content;

namespace Domain.Abstractions.Repositories.Content;

public interface IPageContentRepository
{
    Task<PageContent?> GetByKeyAsync(string pageKey, CancellationToken ct = default);

    Task<IReadOnlyList<PageContent>> GetAllAsync(CancellationToken ct = default);

    Task<int> UpsertAsync(PageContent page, CancellationToken ct = default);
}