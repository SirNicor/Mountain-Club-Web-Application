namespace Application.Contracts.Events;

public sealed record EventImageDto(
    int Id,
    int EventId,
    string FileUrl,
    string? ThumbnailUrl,
    string FileName,
    string FileType,
    long FileSize,
    int Width,
    int Height,
    int SortOrder,
    bool IsCover,
    string Description,
    DateTime UploadDate,
    int UploadedByUserId);