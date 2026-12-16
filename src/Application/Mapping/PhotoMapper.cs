#nullable enable
using Application.Contracts.Media;
using Domain.Entities.Media;

namespace Application.Mapping;

public sealed class PhotoMapper
{
    public PhotoDto ToDto(Photo p) =>
        new(p.Id, p.AlbumId, "/uploads/" + p.FilePath,
            p.ThumbnailPath is null ? null : "/uploads/" + p.ThumbnailPath,
            p.FileName, p.FileType, p.FileSize, p.Width, p.Height, p.SortOrder, p.IsCover,
            p.Description, p.UploadDate, p.UploadedByUserId);
}