#nullable enable
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class EntityImageEndpoints
{
    public static WebApplication MapEntityImageEndpoints(this WebApplication app)
    {
        app.MapGet("/api/articles/{id:int}/images", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.ArticleDetail, RbacActivities.View, ct);
            return Results.Ok(await service.GetArticleImagesAsync(id, ct));
        }).AllowAnonymous();

        app.MapGet("/api/events/{id:int}/images", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventDetail, RbacActivities.View, ct);
            return Results.Ok(await service.GetEventImagesAsync(id, ct));
        }).AllowAnonymous();

        app.MapPost("/api/admin/articles/{id:int}/images", async (
            int id, HttpRequest request, IEntityImageService service, ICurrentUserAccessor currentUser,
            IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.ArticleEdit, RbacActivities.Upload, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.ArticleEdit, RbacActivities.Upload);
            if (!request.HasFormContentType) return Results.BadRequest("Ожидается multipart/form-data.");
            var form = await request.ReadFormAsync(ct);
            var file = form.Files.GetFile("file");
            if (file is null || file.Length == 0) return Results.BadRequest("Файл не передан.");
            var description = form["description"].ToString();
            await using var stream = file.OpenReadStream();
            var dto = await service.UploadArticleImageAsync(id, userId, stream, file.FileName, file.ContentType, file.Length, description, ct);
            return Results.Created($"/api/articles/{id}/images", dto);
        }).RequireAuthorization().DisableAntiforgery();

        app.MapDelete("/api/admin/articles/images/{id:int}", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.ArticleEdit, RbacActivities.Delete, ct);
            var deleted = await service.DeleteArticleImageAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/articles/{id:int}/images/{imageId:int}/cover", async (
            int id, int imageId, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.ArticleEdit, RbacActivities.Update, ct);
            var ok = await service.SetArticleCoverAsync(id, imageId, ct);
            return ok ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPost("/api/admin/events/{id:int}/images", async (
            int id, HttpRequest request, IEntityImageService service, ICurrentUserAccessor currentUser,
            IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventEdit, RbacActivities.Upload, ct);
            var userId = currentUser.UserId ?? throw new PermissionDeniedException(RbacPages.EventEdit, RbacActivities.Upload);
            if (!request.HasFormContentType) return Results.BadRequest("Ожидается multipart/form-data.");
            var form = await request.ReadFormAsync(ct);
            var file = form.Files.GetFile("file");
            if (file is null || file.Length == 0) return Results.BadRequest("Файл не передан.");
            var description = form["description"].ToString();
            await using var stream = file.OpenReadStream();
            var dto = await service.UploadEventImageAsync(id, userId, stream, file.FileName, file.ContentType, file.Length, description, ct);
            return Results.Created($"/api/events/{id}/images", dto);
        }).RequireAuthorization().DisableAntiforgery();

        app.MapDelete("/api/admin/events/images/{id:int}", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventEdit, RbacActivities.Delete, ct);
            var deleted = await service.DeleteEventImageAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/events/{id:int}/images/{imageId:int}/cover", async (
            int id, int imageId, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventEdit, RbacActivities.Update, ct);
            var ok = await service.SetEventCoverAsync(id, imageId, ct);
            return ok ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        return app;
    }
}