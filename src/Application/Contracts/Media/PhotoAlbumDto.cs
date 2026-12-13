namespace Application.Contracts.Media;

public sealed record PhotoAlbumDto(
    int Id,
    string Title,
    string Description,
    int? EventId,
    DateTime UploadDate,
    bool IsPublished,
    bool IsPublic,
    int PhotosCount,
    string? CoverPhotoUrl,
    string? CreatedByName);
