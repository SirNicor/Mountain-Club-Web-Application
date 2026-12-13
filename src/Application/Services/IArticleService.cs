using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Content;
using Domain.Common;

namespace Application.Services;

public interface IArticleService
{
    Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ArticleDto?> GetBySlugAsync(string slug, CancellationToken ct = default);
    Task<PagedResult<ArticleDto>> GetPagedAsync(Domain.Abstractions.Repositories.Content.ArticleFilter filter, CancellationToken ct = default);
    Task<ArticleDto> CreateAsync(CreateArticleRequest request, int authorId, CancellationToken ct = default);
    Task<bool> PublishAsync(int articleId, bool isPublished, CancellationToken ct = default);
    Task<bool> DeleteAsync(int articleId, CancellationToken ct = default);
}
