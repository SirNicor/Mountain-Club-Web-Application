#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Domain.Abstractions.Repositories.Content;
using Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class PublicArticleEndpoints
{
    public static WebApplication MapPublicArticleEndpoints(this WebApplication app)
    {
        app.MapGet("/api/articles", async (
            IArticleService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.Articles, RbacActivities.List, ct);

            var filter = new ArticleFilter
            {
                Page = page,
                PageSize = pageSize,
                IsPublished = true,
                IsGuestVisible = currentUser.UserId is null ? true : null
            };

            var result = await service.GetPagedAsync(filter, ct);
            return Results.Ok(result);
        }).AllowAnonymous();

        app.MapGet("/api/articles/{slug}", async (
            string slug,
            IArticleService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.ArticleDetail, RbacActivities.View, ct);

            var dto = await service.GetBySlugAsync(slug, ct);
            if (dto is null || !dto.IsPublished) return Results.NotFound();

            return Results.Ok(dto);
        }).AllowAnonymous();

        return app;
    }
}