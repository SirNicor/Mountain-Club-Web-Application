#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Lookups;
using Application.Abstractions.Services;
using Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class LookupEndpoints
{
    public static WebApplication MapLookupEndpoints(this WebApplication app)
    {
        app.MapGet("/api/roles", async (IRoleRepository roles, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            var all = await roles.GetAllAsync(ct);
            return Results.Ok(all.Select(r => new { id = r.Id, code = r.Code, name = r.Name }));
        }).AllowAnonymous();

        app.MapGet("/api/tags", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetTagsAsync(ct));
        }).AllowAnonymous();

        app.MapGet("/api/locations", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetLocationsAsync(ct));
        }).AllowAnonymous();

        app.MapGet("/api/locations/{id:int}", async (int id, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventDetail, RbacActivities.View, ct);
            var dto = await service.GetLocationByIdAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).AllowAnonymous();

        app.MapGet("/api/event-types", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetEventTypesAsync(ct));
        }).AllowAnonymous();

        app.MapGet("/api/difficulty-levels", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetDifficultyLevelsAsync(ct));
        }).AllowAnonymous();

        app.MapGet("/api/sport-categories", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetSportCategoriesAsync(ct));
        }).AllowAnonymous();

        app.MapGet("/api/pages/{pageKey}", async (string pageKey, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            var dto = await service.GetPageAsync(pageKey, ct);
            if (dto is null || !dto.IsPublished) return Results.NotFound();
            return Results.Ok(dto);
        }).AllowAnonymous();

        app.MapGet("/api/contacts", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Events, RbacActivities.List, ct);
            return Results.Ok(await service.GetContactsAsync(true, ct));
        }).AllowAnonymous();

        return app;
    }
}