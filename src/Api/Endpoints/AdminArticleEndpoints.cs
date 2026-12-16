#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Content;
using Domain.Abstractions.Repositories.Content;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AdminArticleEndpoints
{
    public static WebApplication MapAdminArticleEndpoints(this WebApplication app)
    {
        app.MapGet("/api/admin/articles", async (
            IArticleService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            bool? isPublished = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminArticles, RbacActivities.List, ct);
            var filter = new ArticleFilter { Page = page, PageSize = pageSize, IsPublished = isPublished };
            var result = await service.GetPagedAsync(filter, ct);
            return Results.Ok(result);
        }).RequireAuthorization();

        app.MapGet("/api/admin/articles/{id:int}", async (
            int id,
            IArticleService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminArticles, RbacActivities.View, ct);
            var dto = await service.GetByIdAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).RequireAuthorization();

        app.MapPost("/api/admin/articles", async (
            CreateArticleRequest request,
            IArticleService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminArticles, RbacActivities.Create, ct);
            var userId = currentUser.UserId
                         ?? throw new PermissionDeniedException(RbacPages.AdminArticles, RbacActivities.Create);

            var dto = await service.CreateAsync(request, userId, ct);
            return Results.Created($"/api/admin/articles/{dto.Id}", dto);
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<CreateArticleRequest>>();

        app.MapPatch("/api/admin/articles/{id:int}/publish", async (
            int id,
            IArticleService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminArticles, RbacActivities.Publish, ct);
            var updated = await service.PublishAsync(id, true, ct);
            return updated ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/articles/{id:int}/unpublish", async (
            int id,
            IArticleService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminArticles, RbacActivities.Publish, ct);
            var updated = await service.PublishAsync(id, false, ct);
            return updated ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        app.MapDelete("/api/admin/articles/{id:int}", async (
            int id,
            IArticleService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminArticles, RbacActivities.Delete, ct);
            var deleted = await service.DeleteAsync(id, ct);
            return deleted ? Results.Ok() : Results.NotFound();
        }).RequireAuthorization();

        return app;
    }
}