#nullable enable

using System;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Media;

public enum AlbumSortField
{
    UploadDate,
    Title,
    PhotosCount,
    EventDate,
    EventType
}

public sealed record AlbumFilter : PagedRequest
{
    public int? EventId { get; init; }

    public int? EventTypeId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public bool? IsPublished { get; init; }

    public bool? IsPublic { get; init; }

    public AlbumSortField SortBy { get; init; } = AlbumSortField.UploadDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}