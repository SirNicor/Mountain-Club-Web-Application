#nullable enable
using System;

namespace Application.Contracts.Media;

public sealed record PhotoDto(
    int Id,
    int AlbumId,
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