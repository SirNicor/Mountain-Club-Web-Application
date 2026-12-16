using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Contracts.Media;
using Application.Mapping;
using Application.Services;
using Domain.Abstractions.Repositories.Identity;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;
using Domain.Entities.Identity;
using Domain.Entities.Media;
using Domain.Exceptions;
using Moq;
using Xunit;

namespace MountainClub.UnitTests;

public class MediaServiceTests
{
    private const int AlbumId = 5;
    private const int PhotoId = 11;
    private const int UserId = 2;
    private const int NewPhotoId = 77;
    private const int NewAlbumId = 9;

    private static readonly DateTime FixedUtc = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private readonly Mock<IPhotoRepository> _photoRepo = new();
    private readonly Mock<IPhotoAlbumRepository> _albumRepo = new();
    private readonly Mock<IFileValidator> _fileValidator = new();
    private readonly Mock<IImageProcessor> _imageProcessor = new();
    private readonly Mock<IFileStorage> _fileStorage = new();
    private readonly Mock<IUploadLimits> _limits = new();
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IClock> _clock = new();
    private readonly PhotoService _photoService;
    private readonly AlbumService _albumService;

    public MediaServiceTests()
    {
        _clock.Setup(c => c.UtcNow).Returns(FixedUtc);
        _limits.Setup(l => l.ThumbnailMaxWidth).Returns(300);
        _limits.Setup(l => l.ThumbnailMaxHeight).Returns(300);

        _photoService = new PhotoService(
            _photoRepo.Object, _albumRepo.Object, _fileValidator.Object,
            _imageProcessor.Object, _fileStorage.Object, _limits.Object,
            new FakeUnitOfWork(), _clock.Object, new PhotoMapper());

        _albumService = new AlbumService(
            _albumRepo.Object, _photoRepo.Object, _userRepo.Object,
            _fileStorage.Object, new FakeUnitOfWork(), _clock.Object, new AlbumMapper());
    }

    // ---------- PhotoService.DeleteAsync ----------

    [Fact]
    public async Task PhotoDelete_CoverPhoto_ClearsCoverUpdatesCountAndDeletesFiles()
    {
        SetupPhoto(isCover: true);
        _photoRepo.Setup(r => r.DeleteAsync(PhotoId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _albumRepo.Setup(r => r.SetCoverAsync(AlbumId, null, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _albumRepo.Setup(r => r.UpdatePhotoCountAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _photoService.DeleteAsync(PhotoId);

        Assert.True(result);
        _albumRepo.Verify(r => r.SetCoverAsync(AlbumId, null, It.IsAny<CancellationToken>()), Times.Once);
        _albumRepo.Verify(r => r.UpdatePhotoCountAsync(AlbumId, It.IsAny<CancellationToken>()), Times.Once);
        _fileStorage.Verify(r => r.DeleteAsync("albums/5/photo.jpg", It.IsAny<CancellationToken>()), Times.Once);
        _fileStorage.Verify(r => r.DeleteAsync("albums/5/thumb_photo.jpg", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PhotoDelete_NonCover_DoesNotClearCover()
    {
        SetupPhoto(isCover: false);
        _photoRepo.Setup(r => r.DeleteAsync(PhotoId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        _albumRepo.Setup(r => r.UpdatePhotoCountAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _photoService.DeleteAsync(PhotoId);

        Assert.True(result);
        _albumRepo.Verify(r => r.SetCoverAsync(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<CancellationToken>()), Times.Never);
        _fileStorage.Verify(r => r.DeleteAsync("albums/5/photo.jpg", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PhotoDelete_WhenRepoReturnsFalse_DoesNotDeleteFiles()
    {
        SetupPhoto(isCover: false);
        _photoRepo.Setup(r => r.DeleteAsync(PhotoId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await _photoService.DeleteAsync(PhotoId);

        Assert.False(result);
        _fileStorage.Verify(r => r.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _albumRepo.Verify(r => r.UpdatePhotoCountAsync(It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PhotoDelete_NotFound_ThrowsNotFoundException()
    {
        _photoRepo.Setup(r => r.GetByIdAsync(PhotoId, It.IsAny<CancellationToken>())).ReturnsAsync((Photo?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _photoService.DeleteAsync(PhotoId));
    }

    // ---------- PhotoService.ReorderAsync ----------

    [Fact]
    public async Task PhotoReorder_DelegatesToRepository()
    {
        var ids = new List<int> { 3, 1, 2 };

        var result = await _photoService.ReorderAsync(AlbumId, ids);

        Assert.True(result);
        _photoRepo.Verify(r => r.ReorderAsync(AlbumId, ids, It.IsAny<CancellationToken>()), Times.Once);
    }

    // ---------- PhotoService.UploadAsync ----------

    [Fact]
    public async Task Upload_Valid_CreatesPhotoAndUpdatesCount()
    {
        SetupUploadHappyPath();
        using var content = new MemoryStream(new byte[] { 1, 2, 3 });

        var result = await _photoService.UploadAsync(AlbumId, UserId, content, "photo.jpg", "image/jpeg", 3, "desc");

        Assert.NotNull(result);
        _photoRepo.Verify(r => r.BulkCreateAsync(It.Is<IEnumerable<Photo>>(x =>
            System.Linq.Enumerable.First(x).AlbumId == AlbumId &&
            System.Linq.Enumerable.First(x).SortOrder == 3), It.IsAny<CancellationToken>()), Times.Once);
        _albumRepo.Verify(r => r.UpdatePhotoCountAsync(AlbumId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Upload_ThumbnailSaveFails_DeletesOriginalFile()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(ValidAlbum());
        _fileValidator.Setup(v => v.ValidateAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(FileValidationResult.Ok());
        _imageProcessor.Setup(p => p.GetDimensionsAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ImageDimensions(800, 600));
        _fileStorage.Setup(s => s.SaveAsync(It.IsAny<Stream>(), "photo.jpg", It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("albums/5/photo.jpg");
        _fileStorage.Setup(s => s.OpenReadAsync("albums/5/photo.jpg", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemoryStream(new byte[] { 1, 2, 3 }));
        _imageProcessor.Setup(p => p.ResizeAsync(It.IsAny<Stream>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemoryStream(new byte[] { 4, 5 }));
        _fileStorage.Setup(s => s.SaveAsync(It.IsAny<Stream>(), "thumb_photo.jpg", It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new InvalidOperationException("thumb save failed"));
        using var content = new MemoryStream(new byte[] { 1, 2, 3 });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _photoService.UploadAsync(AlbumId, UserId, content, "photo.jpg", "image/jpeg", 3, "desc"));

        _fileStorage.Verify(r => r.DeleteAsync("albums/5/photo.jpg", It.IsAny<CancellationToken>()), Times.Once);
        _photoRepo.Verify(r => r.BulkCreateAsync(It.IsAny<IEnumerable<Photo>>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Upload_DescriptionTooLong_ThrowsBusinessException()
    {
        using var content = new MemoryStream(new byte[] { 1 });

        await Assert.ThrowsAsync<BusinessException>(() =>
            _photoService.UploadAsync(AlbumId, UserId, content, "photo.jpg", "image/jpeg", 1, new string('a', 256)));

        _fileStorage.Verify(r => r.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Upload_AlbumNotFound_ThrowsNotFoundException()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync((PhotoAlbum?)null);
        using var content = new MemoryStream(new byte[] { 1 });

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _photoService.UploadAsync(AlbumId, UserId, content, "photo.jpg", "image/jpeg", 1, "desc"));
    }

    [Fact]
    public async Task Upload_InvalidFile_ThrowsBusinessExceptionAndNoSave()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(ValidAlbum());
        _fileValidator.Setup(v => v.ValidateAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(FileValidationResult.Fail("bad signature"));
        using var content = new MemoryStream(new byte[] { 1 });

        await Assert.ThrowsAsync<BusinessException>(() =>
            _photoService.UploadAsync(AlbumId, UserId, content, "photo.jpg", "image/jpeg", 1, "desc"));

        _fileStorage.Verify(r => r.SaveAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- AlbumService.DeleteAsync ----------

    [Fact]
    public async Task AlbumDelete_RemovesPhotoFilesAfterDelete()
    {
        var photos = new List<Photo>
        {
            new() { Id = 1, FilePath = "albums/5/p1.jpg", ThumbnailPath = "albums/5/t1.jpg" },
            new() { Id = 2, FilePath = "albums/5/p2.jpg", ThumbnailPath = null }
        };
        _photoRepo.Setup(r => r.GetPagedByAlbumAsync(AlbumId, It.IsAny<PagedRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Photo>(photos, photos.Count, 1, 1000));
        _albumRepo.Setup(r => r.DeleteAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _albumService.DeleteAsync(AlbumId);

        Assert.True(result);
        _fileStorage.Verify(r => r.DeleteAsync("albums/5/p1.jpg", It.IsAny<CancellationToken>()), Times.Once);
        _fileStorage.Verify(r => r.DeleteAsync("albums/5/t1.jpg", It.IsAny<CancellationToken>()), Times.Once);
        _fileStorage.Verify(r => r.DeleteAsync("albums/5/p2.jpg", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AlbumDelete_WhenNotDeleted_DoesNotRemoveFiles()
    {
        var photos = new List<Photo> { new() { Id = 1, FilePath = "albums/5/p1.jpg", ThumbnailPath = null } };
        _photoRepo.Setup(r => r.GetPagedByAlbumAsync(AlbumId, It.IsAny<PagedRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<Photo>(photos, photos.Count, 1, 1000));
        _albumRepo.Setup(r => r.DeleteAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var result = await _albumService.DeleteAsync(AlbumId);

        Assert.False(result);
        _fileStorage.Verify(r => r.DeleteAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // ---------- AlbumService.SetPublishedAsync ----------

    [Fact]
    public async Task AlbumSetPublished_AlreadyInState_IsIdempotent()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(AlbumWithPublished(true));

        var result = await _albumService.SetPublishedAsync(AlbumId, true);

        Assert.True(result);
        _albumRepo.Verify(r => r.SetPublishedAsync(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AlbumSetPublished_ChangesState()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(AlbumWithPublished(false));
        _albumRepo.Setup(r => r.SetPublishedAsync(AlbumId, true, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _albumService.SetPublishedAsync(AlbumId, true);

        Assert.True(result);
        _albumRepo.Verify(r => r.SetPublishedAsync(AlbumId, true, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AlbumSetPublished_NotFound_ThrowsNotFoundException()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync((PhotoAlbum?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _albumService.SetPublishedAsync(AlbumId, true));
    }

    // ---------- AlbumService.SetCoverAsync ----------

    [Fact]
    public async Task AlbumSetCover_DelegatesToRepository()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(AlbumWithPublished(false));
        _albumRepo.Setup(r => r.SetCoverAsync(AlbumId, PhotoId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _albumService.SetCoverAsync(AlbumId, PhotoId);

        Assert.True(result);
        _albumRepo.Verify(r => r.SetCoverAsync(AlbumId, PhotoId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AlbumSetCover_NotFound_ThrowsNotFoundException()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync((PhotoAlbum?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _albumService.SetCoverAsync(AlbumId, PhotoId));
    }

    // ---------- AlbumService.CreateAsync / UpdateAsync ----------

    [Fact]
    public async Task AlbumCreate_InitializesUnpublishedWithZeroPhotos()
    {
        _albumRepo.Setup(r => r.CreateAsync(It.IsAny<PhotoAlbum>(), It.IsAny<CancellationToken>())).ReturnsAsync(NewAlbumId);
        _userRepo.Setup(r => r.GetByIdAsync(UserId, It.IsAny<CancellationToken>())).ReturnsAsync(new User { Id = UserId, Login = "author" });

        var result = await _albumService.CreateAsync(new CreateAlbumRequest("Title", "Desc", null, true), UserId);

        Assert.NotNull(result);
        _albumRepo.Verify(r => r.CreateAsync(It.Is<PhotoAlbum>(a =>
            a.IsPublished == false && a.PhotosCount == 0 && a.CreatedByUserId == UserId && a.IsPublic == true),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AlbumUpdate_UpdatesFields()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(AlbumWithPublished(false));
        _albumRepo.Setup(r => r.UpdateAsync(It.IsAny<PhotoAlbum>(), It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var result = await _albumService.UpdateAsync(AlbumId, new UpdateAlbumRequest("NewTitle", "NewDesc", 3, true));

        Assert.True(result);
        _albumRepo.Verify(r => r.UpdateAsync(It.Is<PhotoAlbum>(a => a.Title == "NewTitle" && a.Description == "NewDesc"),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task AlbumUpdate_NotFound_ThrowsNotFoundException()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync((PhotoAlbum?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _albumService.UpdateAsync(AlbumId, new UpdateAlbumRequest("T", "D", null, false)));
    }

    // ---------- Helpers ----------

    private void SetupPhoto(bool isCover)
    {
        _photoRepo.Setup(r => r.GetByIdAsync(PhotoId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Photo
            {
                Id = PhotoId,
                AlbumId = AlbumId,
                IsCover = isCover,
                FilePath = "albums/5/photo.jpg",
                ThumbnailPath = "albums/5/thumb_photo.jpg"
            });
    }

    private void SetupUploadHappyPath()
    {
        _albumRepo.Setup(r => r.GetByIdAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(ValidAlbum());
        _fileValidator.Setup(v => v.ValidateAsync(It.IsAny<Stream>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<long>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(FileValidationResult.Ok());
        _imageProcessor.Setup(p => p.GetDimensionsAsync(It.IsAny<Stream>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ImageDimensions(800, 600));
        _fileStorage.Setup(s => s.SaveAsync(It.IsAny<Stream>(), "photo.jpg", It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("albums/5/photo.jpg");
        _fileStorage.Setup(s => s.SaveAsync(It.IsAny<Stream>(), "thumb_photo.jpg", It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("albums/5/thumb_photo.jpg");
        _fileStorage.Setup(s => s.OpenReadAsync("albums/5/photo.jpg", It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemoryStream(new byte[] { 1, 2, 3 }));
        _imageProcessor.Setup(p => p.ResizeAsync(It.IsAny<Stream>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new MemoryStream(new byte[] { 4, 5 }));
        _photoRepo.Setup(r => r.BulkCreateAsync(It.IsAny<IEnumerable<Photo>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<int> { NewPhotoId });
        _albumRepo.Setup(r => r.UpdatePhotoCountAsync(AlbumId, It.IsAny<CancellationToken>())).ReturnsAsync(true);
    }

    private static PhotoAlbum ValidAlbum() => new()
    {
        Id = AlbumId,
        Title = "Album",
        Description = "Desc",
        PhotosCount = 3,
        CreatedByUserId = UserId,
        IsPublished = true,
        IsPublic = true
    };

    private static PhotoAlbum AlbumWithPublished(bool published) => new()
    {
        Id = AlbumId,
        Title = "Album",
        Description = "Desc",
        PhotosCount = 0,
        CreatedByUserId = UserId,
        IsPublished = published,
        IsPublic = true
    };

    private sealed class FakeUnitOfWork : IUnitOfWork
    {
        public Task<TResult> ExecuteAsync<TResult>(Func<CancellationToken, Task<TResult>> action, CancellationToken ct = default)
            => action(ct);

        public Task ExecuteAsync(Func<CancellationToken, Task> action, CancellationToken ct = default)
            => action(ct);
    }
}