#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Media;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;

namespace Application.Abstractions.Services;

public interface IAlbumService
{
    Task<PhotoAlbumDto?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PagedResult<PhotoAlbumDto>> GetPagedAsync(AlbumFilter filter, CancellationToken ct = default);

    Task<IReadOnlyList<PhotoAlbumDto>> GetByEventIdAsync(int eventId, CancellationToken ct = default);

    Task<PhotoAlbumDto> CreateAsync(CreateAlbumRequest request, int createdByUserId, CancellationToken ct = default);

    Task<bool> UpdateAsync(int albumId, UpdateAlbumRequest request, CancellationToken ct = default);

    Task<bool> DeleteAsync(int albumId, CancellationToken ct = default);

    Task<bool> SetPublishedAsync(int albumId, bool isPublished, CancellationToken ct = default);

    Task<bool> SetCoverAsync(int albumId, int? photoId, CancellationToken ct = default);
}