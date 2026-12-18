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

    public async Task<IReadOnlyList<ArticleImageDto>> GetArticleImagesAsync(int articleId, CancellationToken ct = default)
    {
        var list = await _articleImages.GetByEntityAsync(articleId, ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<ArticleImageDto> UploadArticleImageAsync(int articleId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default)
    {
        EnsureMeta(fileName, contentType, description);
        _ = await _articles.GetByIdAsync(articleId, ct) ?? throw new NotFoundException("Article", articleId);
        var stored = await StoreAsync(content, fileName, contentType, length, "articles/" + articleId, ct);
        var count = await _articleImages.CountAsync(articleId, ct);
        var image = new ArticleImage
        {
            ArticleId = articleId,
            FileSize = length,
            Width = stored.width,
            Height = stored.height,
            UploadDate = _clock.UtcNow,
            SortOrder = count,
            IsCover = count == 0,
            UploadedByUserId = userId,
            FilePath = stored.filePath,
            ThumbnailPath = stored.thumbPath,
            Description = description,
            FileName = fileName,
            FileType = contentType
        };
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            image.Id = await _articleImages.CreateAsync(image, ct);
            return ToDto(image);
        }, ct);
    }

    public async Task<bool> DeleteArticleImageAsync(int imageId, CancellationToken ct = default)
    {
        var image = await _articleImages.GetByIdAsync(imageId, ct) ?? throw new NotFoundException("ArticleImage", imageId);
        var deleted = await _unitOfWork.ExecuteAsync(async ct =>
        {
            if (image.IsCover) await _articleImages.SetCoverAsync(image.ArticleId, null, ct);
            return await _articleImages.DeleteAsync(imageId, ct);
        }, ct);
        if (deleted)
        {
            await _fileStorage.DeleteAsync(image.FilePath, ct);
            if (image.ThumbnailPath is not null) await _fileStorage.DeleteAsync(image.ThumbnailPath, ct);
        }
        return deleted;
    }

    public async Task<bool> SetArticleCoverAsync(int articleId, int imageId, CancellationToken ct = default)
    {
        var image = await _articleImages.GetByIdAsync(imageId, ct) ?? throw new NotFoundException("ArticleImage", imageId);
        if (image.ArticleId != articleId) throw new BusinessException("Изображение не принадлежит статье.");
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            await _articleImages.SetCoverAsync(articleId, imageId, ct);
            return true;
        }, ct);
    }

    public async Task<IReadOnlyList<EventImageDto>> GetEventImagesAsync(int eventId, CancellationToken ct = default)
    {
        var list = await _eventImages.GetByEntityAsync(eventId, ct);
        return list.Select(ToDto).ToList();
    }

    public async Task<EventImageDto> UploadEventImageAsync(int eventId, int userId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default)
    {
        EnsureMeta(fileName, contentType, description);
        _ = await _events.GetByIdAsync(eventId, ct) ?? throw new NotFoundException("Event", eventId);
        var stored = await StoreAsync(content, fileName, contentType, length, "events/" + eventId, ct);
        var count = await _eventImages.CountAsync(eventId, ct);
        var image = new EventImage
        {
            EventId = eventId,
            FileSize = length,
            Width = stored.width,
            Height = stored.height,
            UploadDate = _clock.UtcNow,
            SortOrder = count,
            IsCover = count == 0,
            UploadedByUserId = userId,
            FilePath = stored.filePath,
            ThumbnailPath = stored.thumbPath,
            Description = description,
            FileName = fileName,
            FileType = contentType
        };
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            image.Id = await _eventImages.CreateAsync(image, ct);
            return ToDto(image);
        }, ct);
    }

    public async Task<bool> DeleteEventImageAsync(int imageId, CancellationToken ct = default)
    {
        var image = await _eventImages.GetByIdAsync(imageId, ct) ?? throw new NotFoundException("EventImage", imageId);
        var deleted = await _unitOfWork.ExecuteAsync(async ct =>
        {
            if (image.IsCover) await _eventImages.SetCoverAsync(image.EventId, null, ct);
            return await _eventImages.DeleteAsync(imageId, ct);
        }, ct);
        if (deleted)
        {
            await _fileStorage.DeleteAsync(image.FilePath, ct);
            if (image.ThumbnailPath is not null) await _fileStorage.DeleteAsync(image.ThumbnailPath, ct);
        }
        return deleted;
    }

    public async Task<bool> SetEventCoverAsync(int eventId, int imageId, CancellationToken ct = default)
    {
        var image = await _eventImages.GetByIdAsync(imageId, ct) ?? throw new NotFoundException("EventImage", imageId);
        if (image.EventId != eventId) throw new BusinessException("Изображение не принадлежит событию.");
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            await _eventImages.SetCoverAsync(eventId, imageId, ct);
            return true;
        }, ct);
    }
}