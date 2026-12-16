#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Media;
using Application.Mapping;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;
using Domain.Entities.Media;
using Domain.Exceptions;

namespace Application.Services;

public sealed class AlbumService : IAlbumService
{
    private readonly IPhotoAlbumRepository _repository;
    private readonly IPhotoRepository _photoRepository;
    private readonly IUserRepository _userRepository;
    private readonly IFileStorage _fileStorage;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IClock _clock;
    private readonly AlbumMapper _mapper;

    public AlbumService(
        IPhotoAlbumRepository repository,
        IPhotoRepository photoRepository,
        IUserRepository userRepository,
        IFileStorage fileStorage,
        IUnitOfWork unitOfWork,
        IClock clock,
        AlbumMapper mapper)
    {
        _repository = repository;
        _photoRepository = photoRepository;
        _userRepository = userRepository;
        _fileStorage = fileStorage;
        _unitOfWork = unitOfWork;
        _clock = clock;
        _mapper = mapper;
    }

    public async Task<PhotoAlbumDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var album = await _repository.GetByIdAsync(id, ct);
        if (album is null) return null;
        var user = await _userRepository.GetByIdAsync(album.CreatedByUserId, ct);
        return _mapper.ToDto(album, user?.Login ?? string.Empty);
    }

    public async Task<PagedResult<PhotoAlbumDto>> GetPagedAsync(AlbumFilter filter, CancellationToken ct = default)
    {
        var page = await _repository.GetPagedAsync(filter, ct);
        return await MapPageAsync(page, ct);
    }

    public async Task<IReadOnlyList<PhotoAlbumDto>> GetByEventIdAsync(int eventId, CancellationToken ct = default)
    {
        var albums = await _repository.GetByEventIdAsync(eventId, ct);
        var page = new PagedResult<PhotoAlbum>(albums, albums.Count, 1, albums.Count);
        var mapped = await MapPageAsync(page, ct);
        return mapped.Items;
    }

    public async Task<PhotoAlbumDto> CreateAsync(CreateAlbumRequest request, int createdByUserId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var album = new PhotoAlbum
            {
                Title = request.Title,
                Description = request.Description,
                EventId = request.EventId,
                IsPublic = request.IsPublic,
                IsPublished = false,
                PhotosCount = 0,
                CoverPhotoUrl = null,
                CreatedByUserId = createdByUserId,
                UploadDate = _clock.UtcNow
            };

            album.Id = await _repository.CreateAsync(album, ct);
            var user = await _userRepository.GetByIdAsync(createdByUserId, ct);
            return _mapper.ToDto(album, user?.Login ?? string.Empty);
        }, ct);
    }

    public async Task<bool> UpdateAsync(int albumId, UpdateAlbumRequest request, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var album = await _repository.GetByIdAsync(albumId, ct)
                        ?? throw new NotFoundException("PhotoAlbum", albumId);

            album.Title = request.Title;
            album.Description = request.Description;
            album.EventId = request.EventId;
            album.IsPublic = request.IsPublic;

            return await _repository.UpdateAsync(album, ct);
        }, ct);
    }

    public async Task<bool> DeleteAsync(int albumId, CancellationToken ct = default)
    {
        var photos = await _photoRepository.GetPagedByAlbumAsync(albumId, new PagedRequest { Page = 1, PageSize = 1000 }, ct);

        var deleted = await _unitOfWork.ExecuteAsync(async ct =>
        {
            return await _repository.DeleteAsync(albumId, ct);
        }, ct);

        if (deleted)
        {
            foreach (var photo in photos.Items)
            {
                await _fileStorage.DeleteAsync(photo.FilePath, ct);
                if (photo.ThumbnailPath is not null) await _fileStorage.DeleteAsync(photo.ThumbnailPath, ct);
            }
        }

        return deleted;
    }

    public async Task<bool> SetPublishedAsync(int albumId, bool isPublished, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var album = await _repository.GetByIdAsync(albumId, ct)
                        ?? throw new NotFoundException("PhotoAlbum", albumId);
            if (album.IsPublished == isPublished) return true;
            return await _repository.SetPublishedAsync(albumId, isPublished, ct);
        }, ct);
    }

    public async Task<bool> SetCoverAsync(int albumId, int? photoId, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async ct =>
        {
            var album = await _repository.GetByIdAsync(albumId, ct)
                        ?? throw new NotFoundException("PhotoAlbum", albumId);
            return await _repository.SetCoverAsync(albumId, photoId, ct);
        }, ct);
    }

    private async Task<PagedResult<PhotoAlbumDto>> MapPageAsync(PagedResult<PhotoAlbum> page, CancellationToken ct)
    {
        var authorIds = new HashSet<int>();
        foreach (var album in page.Items) authorIds.Add(album.CreatedByUserId);
        var users = await _userRepository.GetByIdsAsync(authorIds, ct);
        var names = new Dictionary<int, string>();
        foreach (var user in users) names[user.Id] = user.Login;

        var items = new List<PhotoAlbumDto>(page.Items.Count);
        foreach (var album in page.Items)
        {
            var name = names.TryGetValue(album.CreatedByUserId, out var n) ? n : string.Empty;
            items.Add(_mapper.ToDto(album, name));
        }

        return new PagedResult<PhotoAlbumDto>(items, page.TotalCount, page.Page, page.PageSize);
    }
}