#nullable enable
using Application.Contracts.Audit;
using Domain.Entities.Audit;

namespace Application.Mapping;

public sealed class NotificationMapper
{
    public NotificationDto ToDto(Notification n) =>
        new(
            Id: n.Id,
            UserId: n.UserId,
            Title: n.Title,
            Message: n.Message,
            Type: n.Type,
            ActionUrl: n.ActionUrl,
            IsRead: n.IsRead,
            ReadAt: n.ReadAt,
            CreatedAt: n.CreatedAt);
}