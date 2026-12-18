#nullable enable
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Content;
using Application.Contracts.Events;
using Domain.Abstractions.Repositories.Content;
using Domain.Abstractions.Repositories.Events;
using Domain.Entities.Content;
using Domain.Entities.Events;
using Domain.Exceptions;

namespace Application.Services;

public sealed class EntityImageService : IEntityImageService
{
    private readonly IArticleImageRepository _articleImages;
    private readonly IEventImageRepository _eventImages;
    private readonly IArticleRepository _articles;
    private readonly IEventRepository _events;
    private readonly IFileValidator _fileValidator;
    private readonly IImageProcessor _imageProcessor;
    private readonly IFileStorage _fileStorage;
    private readonly IUploadLimits _limits;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;

    public EntityImageService(
        IArticleImageRepository articleImages,
        IEventImageRepository eventImages,
        IArticleRepository articles,
        IEventRepository events,
        IFileValidator fileValidator,
        IImageProcessor imageProcessor,
        IFileStorage fileStorage,
        IUploadLimits limits,
        IUnitOfWork unitOfWork,
        IClock clock)
    {
        _articleImages = articleImages;
        _eventImages = eventImages;
        _articles = articles;
        _events = events;
        _fileValidator = fileValidator;
        _imageProcessor = imageProcessor;
        _fileStorage = fileStorage;
        _limits = limits;
        _unitOfWork = unitOfWork;
        _clock = clock;
    }

    private static string Url(string path) => "/uploads/" + path.Replace('\\', '/');

    private static ArticleImageDto ToDto(ArticleImage x) => new(
        x.Id, x.ArticleId, Url(x.FilePath), x.ThumbnailPath is null ? null : Url(x.ThumbnailPath),
        x.FileName, x.FileType, x.FileSize, x.Width, x.Height, x.SortOrder, x.IsCover,
        x.Description, x.UploadDate, x.UploadedByUserId);

    private static EventImageDto ToDto(EventImage x) => new(
        x.Id, x.EventId, Url(x.FilePath), x.ThumbnailPath is null ? null : Url(x.ThumbnailPath),
        x.FileName, x.FileType, x.FileSize, x.Width, x.Height, x.SortOrder, x.IsCover,
        x.Description, x.UploadDate, x.UploadedByUserId);

    private void EnsureMeta(string fileName, string contentType, string description)
    {
        if (description.Length > 255) throw new BusinessException("Описание фото не должно превышать 255 символов.");
        if (fileName.Length > 255) throw new BusinessException("Имя файла не должно превышать 255 символов.");
        if (contentType.Length > 100) throw new BusinessException("Тип файла не должен превышать 100 символов.");
    }

    private async Task<(string filePath, string? thumbPath, int width, int height)> StoreAsync(
        Stream content, string fileName, string contentType, long length, string subFolder, CancellationToken ct)
    {
        var validation = await _fileValidator.ValidateAsync(content, fileName, contentType, length, ct);
        if (!validation.IsValid) throw new BusinessException(validation.Error ?? "Файл не прошёл валидацию.");

        content.Position = 0;
        var dimensions = await _imageProcessor.GetDimensionsAsync(content, ct);

        string? savedPath = null;
        string? thumbPath = null;
        try
        {
            content.Position = 0;
            savedPath = await _fileStorage.SaveAsync(content, fileName, subFolder, ct);
            var original = await _fileStorage.OpenReadAsync(savedPath, ct)
                           ?? throw new BusinessException("Не удалось прочитать сохранённый файл.");
            await using (original)
            {
                var resized = await _imageProcessor.ResizeAsync(original, _limits.ThumbnailMaxWidth, _limits.ThumbnailMaxHeight, ct);
                await using (resized)
                {
                    thumbPath = await _fileStorage.SaveAsync(resized, "thumb_" + fileName, subFolder, ct);
                }
            }
            return (savedPath, thumbPath, dimensions.Width, dimensions.Height);
        }
        catch
        {
            if (savedPath is not null) await _fileStorage.DeleteAsync(savedPath, ct);
            if (thumbPath is not null) await _fileStorage.DeleteAsync(thumbPath, ct);
            throw;
        }
    }

    private async Task DeleteFilesAsync(string filePath, string? thumbPath, CancellationToken ct)
    {
        await _fileStorage.DeleteAsync(filePath, ct);
        if (thumbPath is not null) await _fileStorage.DeleteAsync(thumbPath, ct);
    }

    public async Task<ArticleImageDto?> GetArticleCoverAsync(int articleId, CancellationToken ct = default)
    {
        var list = await _articleImages.GetByEntityAsync(articleId, ct);
        return list.Count == 0 ? null : ToDto(list[0]);
    }

    public async Task<ArticleImageDto> UpsertArticleCoverAsync(int articleId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default)
    {
        EnsureMeta(fileName, contentType, description);
        _ = await _articles.GetByIdAsync(articleId, ct) ?? throw new NotFoundException("Article", articleId);
        var stored = await StoreAsync(content, fileName, contentType, length, "articles/" + articleId, ct);
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var old = (await _articleImages.GetByEntityAsync(articleId, ct)).FirstOrDefault();
            if (old is not null)
            {
                await _articleImages.DeleteAsync(old.Id, ct);
                await DeleteFilesAsync(old.FilePath, old.ThumbnailPath, ct);
            }
            var image = new ArticleImage
            {
                ArticleId = articleId,
                FileSize = length,
                Width = stored.width,
                Height = stored.height,
                UploadDate = _clock.UtcNow,
                SortOrder = 0,
                IsCover = true,
                UploadedByUserId = userId,
                FilePath = stored.filePath,
                ThumbnailPath = stored.thumbPath,
                Description = description,
                FileName = fileName,
                FileType = contentType
            };
            image.Id = await _articleImages.CreateAsync(image, ct);
            return ToDto(image);
        }, ct);
    }

    public async Task<bool> DeleteArticleCoverAsync(int articleId, CancellationToken ct = default)
    {
        var old = (await _articleImages.GetByEntityAsync(articleId, ct)).FirstOrDefault();
        if (old is null) return false;
        var deleted = await _unitOfWork.ExecuteAsync(ct => _articleImages.DeleteAsync(old.Id, ct), ct);
        if (deleted) await DeleteFilesAsync(old.FilePath, old.ThumbnailPath, ct);
        return deleted;
    }

    public async Task<EventImageDto?> GetEventCoverAsync(int eventId, CancellationToken ct = default)
    {
        var list = await _eventImages.GetByEntityAsync(eventId, ct);
        return list.Count == 0 ? null : ToDto(list[0]);
    }

    public async Task<EventImageDto> UpsertEventCoverAsync(int eventId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default)
    {
        EnsureMeta(fileName, contentType, description);
        _ = await _events.GetByIdAsync(eventId, ct) ?? throw new NotFoundException("Event", eventId);
        var stored = await StoreAsync(content, fileName, contentType, length, "events/" + eventId, ct);
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var old = (await _eventImages.GetByEntityAsync(eventId, ct)).FirstOrDefault();
            if (old is not null)
            {
                await _eventImages.DeleteAsync(old.Id, ct);
                await DeleteFilesAsync(old.FilePath, old.ThumbnailPath, ct);
            }
            var image = new EventImage
            {
                EventId = eventId,
                FileSize = length,
                Width = stored.width,
                Height = stored.height,
                UploadDate = _clock.UtcNow,
                SortOrder = 0,
                IsCover = true,
                UploadedByUserId = userId,
                FilePath = stored.filePath,
                ThumbnailPath = stored.thumbPath,
                Description = description,
                FileName = fileName,
                FileType = contentType
            };
            image.Id = await _eventImages.CreateAsync(image, ct);
            return ToDto(image);
        }, ct);
    }

    public async Task<bool> DeleteEventCoverAsync(int eventId, CancellationToken ct = default)
    {
        var old = (await _eventImages.GetByEntityAsync(eventId, ct)).FirstOrDefault();
        if (old is null) return false;
        var deleted = await _unitOfWork.ExecuteAsync(ct => _eventImages.DeleteAsync(old.Id, ct), ct);
        if (deleted) await DeleteFilesAsync(old.FilePath, old.ThumbnailPath, ct);
        return deleted;
    }
}