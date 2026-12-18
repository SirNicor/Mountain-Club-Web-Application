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
        app.MapGet("/api/articles/{id:int}/cover", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.ArticleDetail, RbacActivities.View, ct);
            var dto = await service.GetArticleCoverAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).AllowAnonymous();

        app.MapGet("/api/events/{id:int}/cover", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventDetail, RbacActivities.View, ct);
            var dto = await service.GetEventCoverAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).AllowAnonymous();

        app.MapPost("/api/admin/articles/{id:int}/cover", async (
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
            var dto = await service.UpsertArticleCoverAsync(id, userId, stream, file.FileName, file.ContentType, file.Length, description, ct);
            return Results.Ok(dto);
        }).RequireAuthorization().DisableAntiforgery();

        app.MapDelete("/api/admin/articles/{id:int}/cover", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.ArticleEdit, RbacActivities.Delete, ct);
            var deleted = await service.DeleteArticleCoverAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPost("/api/admin/events/{id:int}/cover", async (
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
            var dto = await service.UpsertEventCoverAsync(id, userId, stream, file.FileName, file.ContentType, file.Length, description, ct);
            return Results.Ok(dto);
        }).RequireAuthorization().DisableAntiforgery();

        app.MapDelete("/api/admin/events/{id:int}/cover", async (
            int id, IEntityImageService service, IPermissionChecker permissions, CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.EventEdit, RbacActivities.Delete, ct);
            var deleted = await service.DeleteEventCoverAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        return app;
    }
}