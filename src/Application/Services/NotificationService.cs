#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Services;
using Application.Contracts.Audit;
using Application.Mapping;
using Domain.Abstractions.Repositories.Audit;
using Domain.Common;

namespace Application.Services;

public sealed class NotificationService : INotificationService
{
    private readonly INotificationRepository _repository;
    private readonly NotificationMapper _mapper;

    public NotificationService(INotificationRepository repository, NotificationMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<NotificationDto>> GetByUserAsync(int userId, bool? unreadOnly, PagedRequest request, CancellationToken ct = default)
    {
        var page = await _repository.GetByUserPagedAsync(userId, unreadOnly, request, ct);
        var items = new List<NotificationDto>(page.Items.Count);
        foreach (var notification in page.Items) items.Add(_mapper.ToDto(notification));
        return new PagedResult<NotificationDto>(items, page.TotalCount, page.Page, page.PageSize);
    }

    public Task<int> CountUnreadAsync(int userId, CancellationToken ct = default) =>
        _repository.CountUnreadAsync(userId, ct);

    public Task<bool> MarkReadAsync(int notificationId, int userId, CancellationToken ct = default) =>
        _repository.MarkReadAsync(notificationId, userId, ct);

    public Task MarkAllReadAsync(int userId, CancellationToken ct = default) =>
        _repository.MarkAllReadAsync(userId, ct);
}