namespace Application.Contracts.Content;

public sealed record ArticleImageDto(
    int Id,
    int ArticleId,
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