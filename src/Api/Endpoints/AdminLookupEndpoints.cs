#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Content;
using Application.Contracts.Lookups;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AdminLookupEndpoints
{
    public static WebApplication MapAdminLookupEndpoints(this WebApplication app)
    {
        app.MapPost("/api/admin/tags", async (CreateTagRequest request, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Create, ct);
            var dto = await service.CreateTagAsync(request, ct);
            return Results.Created("/api/tags", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateTagRequest>>();

        app.MapPut("/api/admin/tags/{id:int}", async (int id, UpdateTagRequest request, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Update, ct);
            var updated = await service.UpdateTagAsync(id, request, ct);
            return updated ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<UpdateTagRequest>>();

        app.MapDelete("/api/admin/tags/{id:int}", async (int id, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Delete, ct);
            var deleted = await service.DeleteTagAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPost("/api/admin/locations", async (CreateLocationRequest request, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Create, ct);
            var dto = await service.CreateLocationAsync(request, ct);
            return Results.Created($"/api/locations/{dto.Id}", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateLocationRequest>>();

        app.MapPut("/api/admin/locations/{id:int}", async (int id, UpdateLocationRequest request, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Update, ct);
            var updated = await service.UpdateLocationAsync(id, request, ct);
            return updated ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<UpdateLocationRequest>>();

        app.MapDelete("/api/admin/locations/{id:int}", async (int id, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Delete, ct);
            var deleted = await service.DeleteLocationAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapGet("/api/admin/pages", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.List, ct);
            return Results.Ok(await service.GetPagesAsync(ct));
        }).RequireAuthorization();

        app.MapPut("/api/admin/pages/{pageKey}", async (string pageKey, UpsertPageContentRequest request, ILookupService service, ICurrentUserAccessor currentUser, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Update, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.AdminLookups, RbacActivities.Update);
            var dto = await service.UpsertPageAsync(pageKey, request, userId, ct);
            return Results.Ok(dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<UpsertPageContentRequest>>();

        app.MapGet("/api/admin/contacts", async (ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.List, ct);
            return Results.Ok(await service.GetContactsAsync(false, ct));
        }).RequireAuthorization();

        app.MapPost("/api/admin/contacts", async (CreateClubContactRequest request, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Create, ct);
            var dto = await service.CreateContactAsync(request, ct);
            return Results.Created("/api/contacts", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateClubContactRequest>>();

        app.MapPut("/api/admin/contacts/{id:int}", async (int id, UpdateClubContactRequest request, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Update, ct);
            var updated = await service.UpdateContactAsync(id, request, ct);
            return updated ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<UpdateClubContactRequest>>();

        app.MapDelete("/api/admin/contacts/{id:int}", async (int id, ILookupService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminLookups, RbacActivities.Delete, ct);
            var deleted = await service.DeleteContactAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        return app;
    }
}