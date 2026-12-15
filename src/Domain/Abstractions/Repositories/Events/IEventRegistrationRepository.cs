#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Abstractions.Repositories.Events;

public interface IEventRegistrationRepository
{
    Task<EventRegistration?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<EventRegistration?> GetByUserAndEventAsync(int userId, int eventId, CancellationToken ct = default);
    Task<bool> ExistsAsync(int userId, int eventId, CancellationToken ct = default);
    Task<int> CreateAsync(EventRegistration registration, CancellationToken ct = default);
    Task<bool> SetStatusAsync(int registrationId, int statusId, CancellationToken ct = default);
    Task<bool> SetStatusConfirmedAsync(int registrationId, int statusId, int confirmedByUserId, CancellationToken ct = default);
    Task<bool> MarkAttendanceAsync(int registrationId, string statusCode, DateTime attendedAt, int markedByUserId, CancellationToken ct = default);
    Task<int> MarkAttendanceBulkAsync(int eventId, string statusCode, DateTime attendedAt, int markedByUserId, CancellationToken ct = default);
    Task<IReadOnlyList<EventRegistration>> GetConfirmedByEventAsync(int eventId, CancellationToken ct = default);
    Task<PagedResult<EventRegistration>> GetByEventPagedAsync(int eventId, RegistrationFilter filter, CancellationToken ct = default);
    Task<PagedResult<EventRegistration>> GetByUserPagedAsync(int userId, RegistrationFilter filter, CancellationToken ct = default);
    Task<int> CountConfirmedAsync(int eventId, CancellationToken ct = default);
    Task<int> CountByStatusAsync(int eventId, string statusCode, CancellationToken ct = default);
}