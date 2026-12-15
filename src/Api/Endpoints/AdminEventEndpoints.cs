#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Events;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AdminEventEndpoints
{
    public static WebApplication MapAdminEventEndpoints(this WebApplication app)
    {
        app.MapPost("/api/admin/events", async (
            CreateEventRequest request,
            IEventService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Create, ct);
            var userId = currentUser.UserId
                         ?? throw new PermissionDeniedException(RbacPages.AdminEvents, RbacActivities.Create);

            var dto = await service.CreateAsync(request, userId, ct);
            return Results.Created($"/api/events/{dto.Id}", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateEventRequest>>();

        app.MapPut("/api/admin/events/{id:int}", async (
            int id,
            CreateEventRequest request,
            IEventService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Update, ct);
            var userId = currentUser.UserId
                         ?? throw new PermissionDeniedException(RbacPages.AdminEvents, RbacActivities.Update);

            var updated = await service.UpdateAsync(id, request, userId, ct);
            return updated ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateEventRequest>>();

        app.MapPatch("/api/admin/events/{id:int}/publish", async (
            int id,
            IEventService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Publish, ct);
            await service.PublishAsync(id, true, ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/events/{id:int}/unpublish", async (
            int id,
            IEventService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Publish, ct);
            await service.PublishAsync(id, false, ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/events/{id:int}/cancel", async (
            int id,
            string? reason,
            IEventService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Cancel, ct);
            await service.CancelAsync(id, reason ?? "Отменено администратором", ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapDelete("/api/admin/events/{id:int}", async (
            int id,
            IEventService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Delete, ct);
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        return app;
    }
}