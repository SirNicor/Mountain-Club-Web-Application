#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEventRepository
{
    Task<Event?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Event?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<Event>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<PagedResult<Event>> GetPagedAsync(EventFilter filter, CancellationToken ct = default);
    Task<PagedResult<Event>> GetUpcomingAsync(PagedRequest request, CancellationToken ct = default);
    Task<PagedResult<Event>> GetPastAsync(PagedRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<Event>> GetByInstructorIdAsync(int instructorId, CancellationToken ct = default);
    Task<PagedResult<Event>> GetForUserAsync(int userId, EventPeriod period, PagedRequest request, CancellationToken ct = default);
    Task<int> CreateAsync(Event eventEntity, CancellationToken ct = default);
    Task<bool> UpdateAsync(Event eventEntity, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<bool> SetStatusAsync(int eventId, int statusId, CancellationToken ct = default);
    Task<bool> SetPublishedAsync(int eventId, bool isPublished, CancellationToken ct = default);
    Task<bool> CancelAsync(int eventId, string reason, CancellationToken ct = default);
    Task<bool> TryIncrementParticipantsAsync(int eventId, CancellationToken ct = default);
    Task<bool> TryDecrementParticipantsAsync(int eventId, CancellationToken ct = default);
}