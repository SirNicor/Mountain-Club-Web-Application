#nullable enable
using System;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Media;

namespace Application.Validators;

public sealed class AlbumSortFieldValidator : ISortFieldValidator<AlbumSortField>
{
    public bool IsSupported(AlbumSortField sortField) => Enum.IsDefined(sortField);

    public string ResolveColumn(AlbumSortField sortField) => sortField switch
    {
        AlbumSortField.UploadDate => "pa.upload_date",
        AlbumSortField.Title => "pa.title",
        AlbumSortField.PhotosCount => "pa.photos_count",
        AlbumSortField.EventDate => "ev.event_date",
        AlbumSortField.EventType => "et.name",
        _ => "pa.upload_date"
    };
}