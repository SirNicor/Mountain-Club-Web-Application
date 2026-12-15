#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Audit;
using Domain.Common;

namespace Application.Abstractions.Services;

public interface INotificationService
{
    Task<PagedResult<NotificationDto>> GetByUserAsync(int userId, bool? unreadOnly, PagedRequest request, CancellationToken ct = default);
    Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);
    Task<bool> MarkReadAsync(int notificationId, int userId, CancellationToken ct = default);
    Task MarkAllReadAsync(int userId, CancellationToken ct = default);
}