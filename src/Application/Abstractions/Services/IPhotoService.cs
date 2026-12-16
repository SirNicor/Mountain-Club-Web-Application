#nullable enable
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Media;
using Domain.Common;

namespace Application.Abstractions.Services;

public interface IPhotoService
{
    Task<PagedResult<PhotoDto>> GetByAlbumAsync(int albumId, PagedRequest request, CancellationToken ct = default);

    Task<PhotoDto> UploadAsync(int albumId, int uploadedByUserId, Stream content, string fileName, string contentType, long length, string description, CancellationToken ct = default);

    Task<bool> DeleteAsync(int photoId, CancellationToken ct = default);

    Task<bool> ReorderAsync(int albumId, IReadOnlyList<int> orderedPhotoIds, CancellationToken ct = default);
}