#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Api.Http;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Domain.Abstractions.Repositories.Events;
using Domain.Common;
using Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class EventEndpoints
{
    public static WebApplication MapEventEndpoints(this WebApplication app)
    {
        app.MapGet("/api/events", async (
            IEventService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            int? eventTypeId = null,
            int? difficultyLevelId = null,
            int? statusId = null,
            int? locationId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            string? search = null,
            string? tagIds = null,
            EventSortField? sortBy = null,
            SortDirection? direction = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);

            var privileged = currentUser.Roles.Contains(RbacRoles.Instructor)
                             || currentUser.Roles.Contains(RbacRoles.Admin);

            var filter = new EventFilter
            {
                Page = page,
                PageSize = pageSize,
                EventTypeId = eventTypeId,
                DifficultyLevelId = difficultyLevelId,
                StatusId = statusId,
                LocationId = locationId,
                DateFrom = dateFrom,
                DateTo = dateTo,
                Search = search,
                TagIds = QueryParsing.ParseIds(tagIds),
                OnlyPublished = !privileged,
                SortBy = sortBy ?? EventSortField.EventDate,
                Direction = direction ?? SortDirection.Desc
            };

            return Results.Ok(await service.GetPagedAsync(filter, ct));
        });

        app.MapGet("/api/events/upcoming", async (
            IEventService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetUpcomingAsync(new PagedRequest { Page = page, PageSize = pageSize }, ct));
        });

        app.MapGet("/api/events/past", async (
            IEventService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetPastAsync(new PagedRequest { Page = page, PageSize = pageSize }, ct));
        });

        app.MapGet("/api/events/{id:int}", async (
            int id,
            IEventService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.EventDetail, RbacActivities.View, ct);

            var dto = await service.GetByIdAsync(id, ct);
            if (dto is null) return Results.NotFound();

            var privileged = currentUser.Roles.Contains(RbacRoles.Instructor)
                             || currentUser.Roles.Contains(RbacRoles.Admin);

            if (!privileged && (!dto.IsPublished || dto.IsCancelled)) return Results.NotFound();

            return Results.Ok(dto);
        });

        return app;
    }
}