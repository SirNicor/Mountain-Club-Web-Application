#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Media;

namespace Domain.Abstractions.Repositories.Media;

public interface IPhotoAlbumRepository
{
    Task<PhotoAlbum?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PhotoAlbum?> GetByIdWithEventAsync(int id, CancellationToken ct = default);

    Task<PagedResult<PhotoAlbum>> GetPagedAsync(AlbumFilter filter, CancellationToken ct = default);

    Task<IReadOnlyList<PhotoAlbum>> GetByEventIdAsync(int eventId, CancellationToken ct = default);

    Task<int> CreateAsync(PhotoAlbum album, CancellationToken ct = default);

    Task<bool> UpdateAsync(PhotoAlbum album, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task<bool> SetCoverAsync(int albumId, int? coverPhotoId, CancellationToken ct = default);

    Task<bool> UpdatePhotoCountAsync(int albumId, CancellationToken ct = default);

    Task<bool> SetPublishedAsync(int albumId, bool isPublished, CancellationToken ct = default);
}