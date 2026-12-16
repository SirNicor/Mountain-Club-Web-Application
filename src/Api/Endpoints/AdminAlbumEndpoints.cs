#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Media;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AdminAlbumEndpoints
{
    public static WebApplication MapAdminAlbumEndpoints(this WebApplication app)
    {
        app.MapGet("/api/admin/albums", async (
            IAlbumService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            bool? isPublished = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.List, ct);
            var filter = new AlbumFilter { Page = page, PageSize = pageSize, IsPublished = isPublished };
            var result = await service.GetPagedAsync(filter, ct);
            return Results.Ok(result);
        }).RequireAuthorization();

        app.MapGet("/api/admin/albums/{id:int}", async (
            int id,
            IAlbumService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.View, ct);
            var dto = await service.GetByIdAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).RequireAuthorization();

        app.MapPost("/api/admin/albums", async (
            CreateAlbumRequest request,
            IAlbumService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Create, ct);
            var userId = currentUser.UserId
                         ?? throw new PermissionDeniedException(RbacPages.AdminAlbums, RbacActivities.Create);
            var dto = await service.CreateAsync(request, userId, ct);
            return Results.Created($"/api/admin/albums/{dto.Id}", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateAlbumRequest>>();

        app.MapPut("/api/admin/albums/{id:int}", async (
            int id,
            UpdateAlbumRequest request,
            IAlbumService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Update, ct);
            var updated = await service.UpdateAsync(id, request, ct);
            return updated ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<UpdateAlbumRequest>>();

        app.MapPatch("/api/admin/albums/{id:int}/publish", async (
            int id,
            IAlbumService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Publish, ct);
            var updated = await service.SetPublishedAsync(id, true, ct);
            return updated ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/albums/{id:int}/unpublish", async (
            int id,
            IAlbumService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Publish, ct);
            var updated = await service.SetPublishedAsync(id, false, ct);
            return updated ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapDelete("/api/admin/albums/{id:int}", async (
            int id,
            IAlbumService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Delete, ct);
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/albums/{id:int}/cover", async (
            int id,
            SetCoverRequest request,
            IAlbumService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Update, ct);
            var updated = await service.SetCoverAsync(id, request.PhotoId, ct);
            return updated ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapGet("/api/admin/albums/{id:int}/photos", async (
            int id,
            IPhotoService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 24,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.View, ct);
            var result = await service.GetByAlbumAsync(id, new PagedRequest { Page = page, PageSize = pageSize }, ct);
            return Results.Ok(result);
        }).RequireAuthorization();

        app.MapPost("/api/admin/albums/{id:int}/photos", async (
            int id,
            HttpRequest request,
            IPhotoService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Upload, ct);
            var userId = currentUser.UserId
                         ?? throw new PermissionDeniedException(RbacPages.AdminAlbums, RbacActivities.Upload);

            if (!request.HasFormContentType) return Results.BadRequest("Ожидается multipart/form-data.");
            var form = await request.ReadFormAsync(ct);
            var file = form.Files.GetFile("file");
            if (file is null || file.Length == 0) return Results.BadRequest("Файл не передан.");

            var description = form["description"].ToString();
            await using var stream = file.OpenReadStream();
            var dto = await service.UploadAsync(id, userId, stream, file.FileName, file.ContentType, file.Length, description, ct);
            return Results.Created($"/api/admin/albums/{id}/photos", dto);
        })
        .RequireAuthorization()
        .DisableAntiforgery();

        app.MapDelete("/api/admin/photos/{id:int}", async (
            int id,
            IPhotoService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Delete, ct);
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/albums/{id:int}/photos/reorder", async (
            int id,
            ReorderPhotosRequest request,
            IPhotoService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAlbums, RbacActivities.Update, ct);
            var reordered = await service.ReorderAsync(id, request.PhotoIds, ct);
            return reordered ? Results.Ok() : Results.NotFound();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<ReorderPhotosRequest>>();

        return app;
    }
}