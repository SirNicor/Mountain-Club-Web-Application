namespace Domain.Abstractions.Repositories.Content;

public interface IArticleImageRepository
{
    Task<IReadOnlyList<Domain.Entities.Content.ArticleImage>> GetByEntityAsync(int articleId, CancellationToken ct = default);
    Task<Domain.Entities.Content.ArticleImage?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> CountAsync(int articleId, CancellationToken ct = default);
    Task<int> CreateAsync(Domain.Entities.Content.ArticleImage image, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task SetCoverAsync(int articleId, int? imageId, CancellationToken ct = default);
}