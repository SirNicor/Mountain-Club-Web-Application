#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Media;

namespace Domain.Abstractions.Repositories.Media;

public interface IPhotoRepository
{
    Task<Photo?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PagedResult<Photo>> GetPagedByAlbumAsync(int albumId, PagedRequest request, CancellationToken ct = default);

    Task<Photo?> GetCoverByAlbumIdAsync(int albumId, CancellationToken ct = default);

    Task<IReadOnlyList<int>> BulkCreateAsync(IEnumerable<Photo> photos, CancellationToken ct = default);

    Task<bool> UpdateAsync(Photo photo, CancellationToken ct = default);

    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    Task ReorderAsync(int albumId, IEnumerable<int> orderedPhotoIds, CancellationToken ct = default);
}