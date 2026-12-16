#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Media;
using Application.Mapping;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;
using Domain.Entities.Media;
using Domain.Exceptions;

namespace Application.Services;

public sealed class PhotoService : IPhotoService
{
    private const string SubFolderPrefix = "albums/";

    private readonly IPhotoRepository _repository;
    private readonly IPhotoAlbumRepository _albumRepository;
    private readonly IFileValidator _fileValidator;
    private readonly IImageProcessor _imageProcessor;
    private readonly IFileStorage _fileStorage;
    private readonly IUploadLimits _limits;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly PhotoMapper _mapper;

    public PhotoService(
        IPhotoRepository repository,
        IPhotoAlbumRepository albumRepository,
        IFileValidator fileValidator,
        IImageProcessor imageProcessor,
        IFileStorage fileStorage,
        IUploadLimits limits,
        IUnitOfWork unitOfWork,
        IClock clock,
        PhotoMapper mapper)
    {
        _repository = repository;
        _albumRepository = albumRepository;
        _fileValidator = fileValidator;
        _imageProcessor = imageProcessor;
        _fileStorage = fileStorage;
        _limits = limits;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _mapper = mapper;
    }

    public async Task<PagedResult<PhotoDto>> GetByAlbumAsync(int albumId, PagedRequest request, CancellationToken ct = default)
    {
        var page = await _repository.GetPagedByAlbumAsync(albumId, request, ct);
        var items = new List<PhotoDto>(page.Items.Count);
        foreach (var photo in page.Items) items.Add(_mapper.ToDto(photo));
        return new PagedResult<PhotoDto>(items, page.TotalCount, page.Page, page.PageSize);
    }

    public async Task<PhotoDto> UploadAsync(int albumId, int uploadedByUserId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default)
    {
        if (description.Length > 255) throw new BusinessException("Описание фото не должно превышать 255 символов.");
        if (fileName.Length > 255) throw new BusinessException("Имя файла не должно превышать 255 символов.");
        if (contentType.Length > 100) throw new BusinessException("Тип файла не должен превышать 100 символов.");

        var album = await _albumRepository.GetByIdAsync(albumId, ct)
                    ?? throw new NotFoundException("PhotoAlbum", albumId);

        var validation = await _fileValidator.ValidateAsync(content, fileName, contentType, length, ct);
        if (!validation.IsValid) throw new BusinessException(validation.Error ?? "Файл не прошёл валидацию.");

        content.Position = 0;
        var dimensions = await _imageProcessor.GetDimensionsAsync(content, ct);

        var subFolder = SubFolderPrefix + albumId;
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

            var photo = new Photo
            {
                AlbumId = albumId,
                FileSize = length,
                Width = dimensions.Width,
                Height = dimensions.Height,
                UploadDate = _clock.UtcNow,
                SortOrder = album.PhotosCount,
                IsCover = false,
                UploadedByUserId = uploadedByUserId,
                FilePath = savedPath,
                ThumbnailPath = thumbPath,
                Description = description,
                FileName = fileName,
                FileType = contentType
            };

            return await _unitOfWork.ExecuteAsync(async ct =>
            {
                var ids = await _repository.BulkCreateAsync(new[] { photo }, ct);
                photo.Id = ids[0];
                await _albumRepository.UpdatePhotoCountAsync(albumId, ct);
                return _mapper.ToDto(photo);
            }, ct);
        }
        catch
        {
            if (savedPath is not null) await _fileStorage.DeleteAsync(savedPath, ct);
            if (thumbPath is not null) await _fileStorage.DeleteAsync(thumbPath, ct);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int photoId, CancellationToken ct = default)
    {
        var photo = await _repository.GetByIdAsync(photoId, ct)
                    ?? throw new NotFoundException("Photo", photoId);

        var deleted = await _unitOfWork.ExecuteAsync(async ct =>
        {
            if (photo.IsCover) await _albumRepository.SetCoverAsync(photo.AlbumId, null, ct);
            var removed = await _repository.DeleteAsync(photoId, ct);
            if (removed) await _albumRepository.UpdatePhotoCountAsync(photo.AlbumId, ct);
            return removed;
        }, ct);

        if (deleted)
        {
            await _fileStorage.DeleteAsync(photo.FilePath, ct);
            if (photo.ThumbnailPath is not null) await _fileStorage.DeleteAsync(photo.ThumbnailPath, ct);
        }

        return deleted;
    }

    public async Task<bool> ReorderAsync(int albumId, IReadOnlyList<int> orderedPhotoIds, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            await _repository.ReorderAsync(albumId, orderedPhotoIds, ct);
            return true;
        }, ct);
    }
}