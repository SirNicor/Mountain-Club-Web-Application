#nullable enable
using Application.Contracts.Media;
using Domain.Entities.Media;

namespace Application.Mapping;

public sealed class AlbumMapper
{
    public PhotoAlbumDto ToDto(PhotoAlbum a, string createdByName) =>
        new(a.Id, a.Title, a.Description, a.EventId, a.UploadDate, a.IsPublished, a.IsPublic,
            a.PhotosCount, a.CoverPhotoUrl is null ? null : "/uploads/" + a.CoverPhotoUrl, createdByName);
}