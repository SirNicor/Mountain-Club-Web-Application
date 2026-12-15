#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Services;
using Application.Contracts.Content;
using Domain.Abstractions.Repositories.Content;
using Domain.Common;

namespace Application.Services;

public sealed class ArticleService : IArticleService
{
    public Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<ArticleDto?> GetBySlugAsync(string slug, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<PagedResult<ArticleDto>> GetPagedAsync(ArticleFilter filter, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<ArticleDto> CreateAsync(CreateArticleRequest request, int authorId, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<bool> PublishAsync(int articleId, bool isPublished, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<bool> DeleteAsync(int articleId, CancellationToken ct = default) =>
        throw new System.NotImplementedException();
}