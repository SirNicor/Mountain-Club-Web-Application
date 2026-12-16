#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Events;
using Domain.Abstractions.Repositories.Events;
using Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class EquipmentEndpoints
{
    public static WebApplication MapEquipmentEndpoints(this WebApplication app)
    {
        app.MapGet("/api/equipment", async (
            IEquipmentService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            string? search = null,
            string? category = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            var filter = new EquipmentFilter
            {
                Page = page,
                PageSize = pageSize,
                Search = search,
                Category = category,
                IsActive = true
            };
            var result = await service.GetPagedAsync(filter, ct);
            return Results.Ok(result);
        }).AllowAnonymous();

        app.MapGet("/api/equipment/{id:int}", async (
            int id,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventDetail, RbacActivities.View, ct);
            var dto = await service.GetByIdAsync(id, ct);
            if (dto is null || !dto.IsActive) return Results.NotFound();
            return Results.Ok(dto);
        }).AllowAnonymous();

        app.MapGet("/api/events/{eventId:int}/equipment", async (
            int eventId,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventDetail, RbacActivities.View, ct);
            var items = await service.GetEventEquipmentAsync(eventId, ct);
            return Results.Ok(items);
        }).AllowAnonymous();

        app.MapPost("/api/equipment/reserve", async (
            ReserveEquipmentRequest request,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.Create, ct);
            var reserved = await service.ReserveAsync(request, ct);
            return reserved ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<ReserveEquipmentRequest>>();

        app.MapPost("/api/equipment/release", async (
            ReleaseEquipmentRequest request,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.Cancel, ct);
            var released = await service.ReleaseAsync(request, ct);
            return released ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<ReleaseEquipmentRequest>>();

        app.MapPost("/api/equipment/issue", async (
            IssueEquipmentRequest request,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.MarkAttendance, ct);
            var issued = await service.IssueAsync(request, ct);
            return issued ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<IssueEquipmentRequest>>();

        app.MapPost("/api/equipment/return", async (
            ReturnEquipmentRequest request,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Registration, RbacActivities.MarkAttendance, ct);
            var returned = await service.ReturnAsync(request, ct);
            return returned ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<ReturnEquipmentRequest>>();

        return app;
    }
}