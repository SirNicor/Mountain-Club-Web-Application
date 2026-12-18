using Application.Contracts.Content;
using Application.Contracts.Events;

namespace Application.Abstractions.Services;

public interface IEntityImageService
{
    Task<ArticleImageDto?> GetArticleCoverAsync(int articleId, CancellationToken ct = default);
    Task<ArticleImageDto> UpsertArticleCoverAsync(int articleId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default);
    Task<bool> DeleteArticleCoverAsync(int articleId, CancellationToken ct = default);

    Task<EventImageDto?> GetEventCoverAsync(int eventId, CancellationToken ct = default);
    Task<EventImageDto> UpsertEventCoverAsync(int eventId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default);
    Task<bool> DeleteEventCoverAsync(int eventId, CancellationToken ct = default);
}