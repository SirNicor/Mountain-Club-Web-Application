#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Content;

namespace Domain.Abstractions.Repositories.Content;

public interface IArticleRepository
{
    Task<Article?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<Article?> GetBySlugAsync(string slug, CancellationToken ct = default);

    Task<PagedResult<Article>> GetPagedAsync(ArticleFilter filter, CancellationToken ct = default);

    Task<PagedResult<Article>> GetGuestVisiblePagedAsync(PagedRequest request, CancellationToken ct = default);

    Task<int> CreateAsync(Article article, CancellationToken ct = default);

    Task<bool> UpdateAsync(Article article, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task<bool> SetPublishedAsync(int articleId, bool isPublished, CancellationToken ct = default);

    Task IncrementViewsAsync(int articleId, CancellationToken ct = default);
}