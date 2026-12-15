#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Http;
using Application.Abstractions.Ports;
using Application.Abstractions.Services;
using Domain.Constants;
using Domain.Exceptions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AdminEndpoints
{
    public static WebApplication MapAdminEndpoints(this WebApplication app)
    {
        app.MapPatch("/api/admin/users/{userId:int}/approve", async (
            int userId,
            IUserApprovalService service,
            ICurrentUserAccessor currentUser,
            IPermissionChecker permissionChecker,
            HttpContext http,
            CancellationToken ct) =>
        {
            await permissionChecker.EnsureAsync(RbacPages.AdminApprovals, RbacActivities.Approve, ct);

            var adminId = currentUser.UserId
                          ?? throw new PermissionDeniedException(RbacPages.AdminApprovals, RbacActivities.Approve);

            await service.ApproveAsync(userId, adminId, http.GetClientIp(), http.GetUserAgent(), ct);
            return Results.Ok();
        }).RequireAuthorization();

        return app;
    }
}