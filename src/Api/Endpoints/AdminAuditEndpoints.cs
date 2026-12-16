#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Domain.Abstractions.Repositories.Audit;
using Domain.Common;
using Domain.Constants;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AdminAuditEndpoints
{
    public static WebApplication MapAdminAuditEndpoints(this WebApplication app)
    {
        app.MapGet("/api/admin/audit", async (
            IAuditService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            int? userId = null,
            string? action = null,
            string? entityType = null,
            int? entityId = null,
            DateTime? dateFrom = null,
            DateTime? dateTo = null,
            AuditSortField? sortBy = null,
            SortDirection? direction = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAudit, RbacActivities.List, ct);

            var filter = new AuditFilter
            {
                Page = page,
                PageSize = pageSize,
                UserId = userId,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SortBy = sortBy ?? AuditSortField.CreatedAt,
                Direction = direction ?? SortDirection.Desc
            };

            return Results.Ok(await service.GetPagedAsync(filter, ct));
        }).RequireAuthorization();

        app.MapGet("/api/admin/audit/{id:int}", async (
            int id,
            IAuditService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminAudit, RbacActivities.View, ct);

            var filter = new AuditFilter
            {
                Page = 1,
                PageSize = 1,
                AuditLogId = id
            };

            var result = await service.GetPagedAsync(filter, ct);
            if (result.Items.Count == 0) return Results.NotFound();

            return Results.Ok(result.Items[0]);
        }).RequireAuthorization();

        return app;
    }
}