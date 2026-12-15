#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Domain.Common;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class NotificationEndpoints
{
    public static WebApplication MapNotificationEndpoints(this WebApplication app)
    {
        app.MapGet("/api/notifications", async (
            INotificationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            bool? unreadOnly = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Notifications, RbacActivities.List, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Notifications, RbacActivities.List);
            return Results.Ok(await service.GetByUserAsync(userId, unreadOnly, new PagedRequest { Page = page, PageSize = pageSize }, ct));
        }).RequireAuthorization();

        app.MapGet("/api/notifications/unread-count", async (
            INotificationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Notifications, RbacActivities.View, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Notifications, RbacActivities.View);
            return Results.Ok(new { count = await service.CountUnreadAsync(userId, ct) });
        }).RequireAuthorization();

        app.MapPatch("/api/notifications/{id:int}/read", async (
            int id,
            INotificationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Notifications, RbacActivities.Update, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Notifications, RbacActivities.Update);
            await service.MarkReadAsync(id, userId, ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/notifications/read-all", async (
            INotificationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Notifications, RbacActivities.Update, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Notifications, RbacActivities.Update);
            await service.MarkAllReadAsync(userId, ct);
            return Results.Ok();
        }).RequireAuthorization();

        return app;
    }
}