#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Audit;

namespace Domain.Abstractions.Repositories.Audit;

public interface INotificationRepository
{
    Task<PagedResult<Notification>> GetByUserPagedAsync(int userId, bool? unreadOnly, PagedRequest request, CancellationToken ct = default);
    Task<int> CountUnreadAsync(int userId, CancellationToken ct = default);
    Task<int> CreateAsync(Notification notification, CancellationToken ct = default);
    Task CreateBulkAsync(IEnumerable<Notification> notifications, CancellationToken ct = default);
    Task<bool> MarkReadAsync(int notificationId, int userId, CancellationToken ct = default);
    Task MarkAllReadAsync(int userId, CancellationToken ct = default);
}