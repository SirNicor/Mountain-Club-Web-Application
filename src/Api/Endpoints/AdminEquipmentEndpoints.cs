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

public static class AdminEquipmentEndpoints
{
    public static WebApplication MapAdminEquipmentEndpoints(this WebApplication app)
    {
        app.MapGet("/api/admin/equipment", async (
            IEquipmentService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            bool? isActive = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.List, ct);
            var filter = new EquipmentFilter { Page = page, PageSize = pageSize, IsActive = isActive };
            var result = await service.GetPagedAsync(filter, ct);
            return Results.Ok(result);
        }).RequireAuthorization();

        app.MapPost("/api/admin/equipment", async (
            CreateEquipmentRequest request,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Create, ct);
            var dto = await service.CreateAsync(request, ct);
            return Results.Created($"/api/equipment/{dto.Id}", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateEquipmentRequest>>();

        app.MapPut("/api/admin/equipment/{id:int}", async (
            int id,
            UpdateEquipmentRequest request,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Update, ct);
            var updated = await service.UpdateAsync(id, request, ct);
            return updated ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<UpdateEquipmentRequest>>();

        app.MapPatch("/api/admin/equipment/{id:int}/activate", async (
            int id,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Publish, ct);
            var updated = await service.SetActiveAsync(id, true, ct);
            return updated ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/equipment/{id:int}/deactivate", async (
            int id,
            IEquipmentService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminEvents, RbacActivities.Publish, ct);
            var updated = await service.SetActiveAsync(id, false, ct);
            return updated ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        return app;
    }
}