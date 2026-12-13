using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Contracts.Events;
using Application.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class RegistrationEndpoints
{
    public static WebApplication MapRegistrationEndpoints(this WebApplication app)
    {
        app.MapPost("/api/registrations", async (
            CreateRegistrationRequest request,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            CancellationToken ct) =>
        {
            if (!currentUser.IsAuthenticated || currentUser.UserId is null)
                return Results.Unauthorized();

            var result = await service.CreateAsync(currentUser.UserId.Value, request, ct);
            return Results.Created($"/api/registrations/{result.Id}", result);
        }).RequireAuthorization();

        return app;
    }
}