#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Tagging;

namespace Domain.Abstractions.Repositories.Tagging;

public interface IArticleTagRepository
{
    Task<IReadOnlyList<ArticleTag>> GetByArticleIdAsync(int articleId, CancellationToken ct = default);

    Task SetTagsAsync(int articleId, IEnumerable<int> tagIds, CancellationToken ct = default);
}