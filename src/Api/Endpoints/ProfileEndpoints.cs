#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Api.Http;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Application.Contracts.Identity;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class ProfileEndpoints
{
    public static WebApplication MapProfileEndpoints(this WebApplication app)
    {
        app.MapGet("/api/profile", async (
            IUserService service,
            ICurrentUserAccessor currentUser,
            CancellationToken ct) =>
        {
            var userId = currentUser.UserId
                         ?? throw new PermissionDeniedException(RbacPages.Profile, RbacActivities.View);

            var dto = await service.GetByIdAsync(userId, ct);
            return dto is null ? Results.NotFound() : Results.Ok(dto);
        }).RequireAuthorization();

        app.MapPut("/api/profile", async (
            AdminUpdateUserRequest request,
            IUserService service,
            ICurrentUserAccessor currentUser,
            HttpContext http,
            CancellationToken ct) =>
        {
            var userId = currentUser.UserId
                         ?? throw new PermissionDeniedException(RbacPages.Profile, RbacActivities.Update);

            await service.UpdateAsync(userId, request, userId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        })
        .RequireAuthorization()
        .AddEndpointFilter<ValidationFilter<AdminUpdateUserRequest>>();

        return app;
    }
}