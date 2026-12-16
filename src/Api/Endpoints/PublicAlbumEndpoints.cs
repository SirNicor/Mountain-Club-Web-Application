#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Media;
using Domain.Abstractions.Repositories.Media;
using Domain.Common;
using Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class PublicAlbumEndpoints
{
    public static WebApplication MapPublicAlbumEndpoints(this WebApplication app)
    {
        app.MapGet("/api/albums", async (
            IAlbumService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Albums, RbacActivities.List, ct);
            var filter = new AlbumFilter
            {
                Page = page,
                PageSize = pageSize,
                IsPublished = true,
                IsPublic = currentUser.UserId is null ? true : null
            };
            var result = await service.GetPagedAsync(filter, ct);
            return Results.Ok(result);
        }).AllowAnonymous();

        app.MapGet("/api/albums/{id:int}", async (
            int id,
            IAlbumService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AlbumDetail, RbacActivities.View, ct);
            var dto = await service.GetByIdAsync(id, ct);
            if (dto is null || !dto.IsPublished) return Results.NotFound();
            if (currentUser.UserId is null && !dto.IsPublic) return Results.NotFound();
            return Results.Ok(dto);
        }).AllowAnonymous();

        app.MapGet("/api/albums/{id:int}/photos", async (
            int id,
            IAlbumService albumService,
            IPhotoService photoService,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 24,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AlbumDetail, RbacActivities.View, ct);
            var album = await albumService.GetByIdAsync(id, ct);
            if (album is null || !album.IsPublished) return Results.NotFound();
            if (currentUser.UserId is null && !album.IsPublic) return Results.NotFound();
            var result = await photoService.GetByAlbumAsync(id, new PagedRequest { Page = page, PageSize = pageSize }, ct);
            return Results.Ok(result);
        }).AllowAnonymous();

        app.MapGet("/api/events/{eventId:int}/albums", async (
            int eventId,
            IAlbumService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.Albums, RbacActivities.List, ct);
            var albums = await service.GetByEventIdAsync(eventId, ct);
            var visible = new List<PhotoAlbumDto>();
            foreach (var album in albums)
            {
                if (!album.IsPublished) continue;
                if (currentUser.UserId is null && !album.IsPublic) continue;
                visible.Add(album);
            }
            return Results.Ok(visible);
        }).AllowAnonymous();

        return app;
    }
}