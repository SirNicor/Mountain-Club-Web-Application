using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Events;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;

namespace Application.Services;

public interface IEventService
{
    Task<EventDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<EventDto>> GetPagedAsync(EventFilter filter, CancellationToken ct = default);
    Task<EventDto> CreateAsync(CreateEventRequest request, int createdByUserId, CancellationToken ct = default);
    Task<bool> UpdateAsync(int eventId, CreateEventRequest request, int updatedByUserId, CancellationToken ct = default);
    Task<bool> PublishAsync(int eventId, bool isPublished, CancellationToken ct = default);
    Task<bool> CancelAsync(int eventId, string reason, CancellationToken ct = default);
    Task<bool> DeleteAsync(int eventId, CancellationToken ct = default);
}
