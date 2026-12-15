#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Api.Http;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Events;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class RegistrationEndpoints
{
    public static WebApplication MapRegistrationEndpoints(this WebApplication app)
    {
        app.MapPost("/api/registrations", async (
            CreateRegistrationRequest request,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.Create, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Registration, RbacActivities.Create);
            var dto = await service.CreateAsync(userId, request, ct);
            return Results.Created($"/api/registrations/{dto.Id}", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateRegistrationRequest>>();

        app.MapPatch("/api/registrations/{id:int}/approve", async (
            int id,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.Approve, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Registration, RbacActivities.Approve);
            await service.ApproveAsync(id, userId, http.GetClientIp(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/registrations/{id:int}/reject", async (
            int id,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.Reject, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Registration, RbacActivities.Reject);
            await service.RejectAsync(id, userId, http.GetClientIp(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/registrations/{id:int}/cancel", async (
            int id,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            HttpContext http,
            CancellationToken ct = default) =>
        {
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Registration, RbacActivities.Cancel);
            await service.CancelMyAsync(id, userId, http.GetClientIp(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/registrations/{id:int}/attendance/{statusCode}", async (
            int id,
            string statusCode,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.MarkAttendance, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Registration, RbacActivities.MarkAttendance);
            await service.MarkAttendanceAsync(id, statusCode, userId, http.GetClientIp(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/events/{eventId:int}/attendance/{statusCode}/bulk", async (
            int eventId,
            string statusCode,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.MarkAttendance, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.Registration, RbacActivities.MarkAttendance);
            var marked = await service.MarkAttendanceBulkAsync(eventId, statusCode, userId, http.GetClientIp(), ct);
            return Results.Ok(new { marked });
        }).RequireAuthorization();

        app.MapGet("/api/events/{eventId:int}/registrations", async (
            int eventId,
            IEventRegistrationService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            int? statusId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            RegistrationSortField? sortBy = null,
            SortDirection? direction = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.List, ct);

            var filter = new RegistrationFilter
            {
                Page = page,
                PageSize = pageSize,
                StatusId = statusId,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SortBy = sortBy ?? RegistrationSortField.RegistrationDate,
                Direction = direction ?? SortDirection.Desc
            };

            return Results.Ok(await service.GetByEventAsync(eventId, filter, ct));
        }).RequireAuthorization();

        app.MapGet("/api/my/registrations", async (
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            int? statusId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            RegistrationSortField? sortBy = null,
            SortDirection? direction = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.MyEvents, RbacActivities.View, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.MyEvents, RbacActivities.View);

            var filter = new RegistrationFilter
            {
                Page = page,
                PageSize = pageSize,
                StatusId = statusId,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SortBy = sortBy ?? RegistrationSortField.RegistrationDate,
                Direction = direction ?? SortDirection.Desc
            };

            return Results.Ok(await service.GetByUserAsync(userId, filter, ct));
        }).RequireAuthorization();

        return app;
    }
}