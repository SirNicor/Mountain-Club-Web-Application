using Application.Contracts.Content;
using Application.Contracts.Events;

namespace Application.Abstractions.Services;

public interface IEntityImageService
{
    Task<IReadOnlyList<ArticleImageDto>> GetArticleImagesAsync(int articleId, CancellationToken ct = default);
    Task<ArticleImageDto> UploadArticleImageAsync(int articleId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default);
    Task<bool> DeleteArticleImageAsync(int imageId, CancellationToken ct = default);
    Task<bool> SetArticleCoverAsync(int articleId, int imageId, CancellationToken ct = default);

    Task<IReadOnlyList<EventImageDto>> GetEventImagesAsync(int eventId, CancellationToken ct = default);
    Task<EventImageDto> UploadEventImageAsync(int eventId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default);
    Task<bool> DeleteEventImageAsync(int imageId, CancellationToken ct = default);
    Task<bool> SetEventCoverAsync(int eventId, int imageId, CancellationToken ct = default);
}