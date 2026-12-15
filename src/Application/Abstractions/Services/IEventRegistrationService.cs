#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Events;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;

namespace Application.Abstractions.Services;

public interface IEventRegistrationService
{
    Task<EventRegistrationDto> CreateAsync(int userId, CreateRegistrationRequest request, CancellationToken ct = default);
    Task<bool> ApproveAsync(int registrationId, int approvedByUserId, string? ipAddress, CancellationToken ct = default);
    Task<bool> RejectAsync(int registrationId, int rejectedByUserId, string? ipAddress, CancellationToken ct = default);
    Task<bool> CancelMyAsync(int registrationId, int userId, string? ipAddress, CancellationToken ct = default);
    Task<bool> MarkAttendanceAsync(int registrationId, string statusCode, int markedByUserId, string? ipAddress, CancellationToken ct = default);
    Task<int> MarkAttendanceBulkAsync(int eventId, string statusCode, int markedByUserId, string? ipAddress, CancellationToken ct = default);
    Task<PagedResult<EventRegistrationDto>> GetByEventAsync(int eventId, RegistrationFilter filter, CancellationToken ct = default);
    Task<PagedResult<EventRegistrationDto>> GetByUserAsync(int userId, RegistrationFilter filter, CancellationToken ct = default);
}