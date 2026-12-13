using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Events;
using Domain.Common;

namespace Application.Services;

public interface IEventRegistrationService
{
    Task<EventRegistrationDto> CreateAsync(int userId, CreateRegistrationRequest request, CancellationToken ct = default);
    Task<bool> ApproveAsync(int registrationId, int approvedByUserId, CancellationToken ct = default);
    Task<bool> RejectAsync(int registrationId, int rejectedByUserId, CancellationToken ct = default);
    Task<bool> MarkAttendanceAsync(int registrationId, int markedByUserId, CancellationToken ct = default);
    Task<PagedResult<EventRegistrationDto>> GetByEventAsync(int eventId, Domain.Abstractions.Repositories.Events.RegistrationFilter filter, CancellationToken ct = default);
    Task<PagedResult<EventRegistrationDto>> GetByUserAsync(int userId, Domain.Abstractions.Repositories.Events.RegistrationFilter filter, CancellationToken ct = default);
}
