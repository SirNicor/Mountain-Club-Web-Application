#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Api.Http;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Identity;
using Domain.Abstractions.Repositories.Identity;
using Domain.Common;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AdminUserEndpoints
{
    public static WebApplication MapAdminUserEndpoints(this WebApplication app)
    {
        app.MapGet("/api/admin/users", async (
            IUserService service,
            IPermissionChecker permissions,
            int page = 1,
            int pageSize = 12,
            string? search = null,
            int? roleId = null,
            bool? isBlocked = null,
            bool? isEmailConfirmed = null,
            UserSortField? sortBy = null,
            SortDirection? direction = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.List, ct);

            var filter = new UserFilter
            {
                Page = page,
                PageSize = pageSize,
                Search = search,
                RoleId = roleId,
                IsBlocked = isBlocked,
                IsEmailConfirmed = isEmailConfirmed,
                SortBy = sortBy ?? UserSortField.CreatedAt,
                Direction = direction ?? SortDirection.Desc
            };

            return Results.Ok(await service.GetPagedAsync(filter, ct));
        }).RequireAuthorization();

        app.MapGet("/api/admin/users/{id:int}", async (
            int id,
            IUserService service,
            IPermissionChecker permissions,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.View, ct);
            var dto = await service.GetByIdAsync(id, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).RequireAuthorization();

        app.MapPut("/api/admin/users/{id:int}", async (
            int id,
            AdminUpdateUserRequest request,
            IUserService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.Update, ct);
            var actorId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminUsers, RbacActivities.Update);

            await service.UpdateAsync(id, request, actorId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<AdminUpdateUserRequest>>();

        app.MapPatch("/api/admin/users/{id:int}/block", async (
            int id,
            IUserService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            string? reason = null,
            CancellationToken ct = default) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.Manage, ct);
            var actorId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminUsers, RbacActivities.Manage);

            await service.BlockAsync(id, actorId, reason, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/users/{id:int}/unblock", async (
            int id,
            IUserService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.Manage, ct);
            var actorId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminUsers, RbacActivities.Manage);

            await service.UnblockAsync(id, actorId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPatch("/api/admin/users/{id:int}/confirm-email", async (
            int id,
            IUserService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.Manage, ct);
            var actorId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminUsers, RbacActivities.Manage);

            await service.ConfirmEmailAsync(id, actorId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPost("/api/admin/users/{id:int}/roles", async (
            int id,
            GrantRoleRequest request,
            IUserService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.Manage, ct);
            var actorId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminUsers, RbacActivities.Manage);

            await service.GrantRoleAsync(id, request.RoleId, actorId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<GrantRoleRequest>>();

        app.MapDelete("/api/admin/users/{id:int}/roles/{roleId:int}", async (
            int id,
            int roleId,
            IUserService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.Manage, ct);
            var actorId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminUsers, RbacActivities.Manage);

            await service.RevokeRoleAsync(id, roleId, actorId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        app.MapPut("/api/admin/users/{id:int}/roles", async (
            int id,
            SetRolesRequest request,
            IUserService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissions,
            HttpContext http,
            CancellationToken ct) =>
        {
            await permissions.EnsureAsync(RbacPages.AdminUsers, RbacActivities.Manage, ct);
            var actorId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminUsers, RbacActivities.Manage);

            await service.SetRolesAsync(id, request.RoleIds, actorId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<SetRolesRequest>>();

        return app;
    }
}