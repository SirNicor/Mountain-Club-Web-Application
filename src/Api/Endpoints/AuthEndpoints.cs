using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Identity;
using Application.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class AuthEndpoints
{
    public static WebApplication MapAuthEndpoints(this WebApplication app)
    {
        app.MapPost("/api/auth/register", async (
            RegisterUserRequest request,
            IAuthenticationService service,
            CancellationToken ct) =>
        {
            var user = await service.RegisterAsync(request, ct);
            return Results.Created($"/api/users/{user.Id}", user);
        });

        app.MapPost("/api/auth/login", async (
            LoginRequest request,
            IAuthenticationService service,
            CancellationToken ct) =>
        {
            var result = await service.LoginAsync(request.LoginOrEmail, request.Password, ct);
            return Results.Ok(result);
        });

        app.MapPost("/api/auth/refresh", async (
            RefreshRequest request,
            IAuthenticationService service,
            CancellationToken ct) =>
        {
            await service.RefreshTokenAsync(request.RefreshToken, ct);
            return Results.Ok();
        });

        app.MapPost("/api/auth/logout", async (
            RefreshRequest request,
            IAuthenticationService service,
            CancellationToken ct) =>
        {
            await service.LogoutAsync(request.RefreshToken, ct);
            return Results.Ok();
        }).RequireAuthorization();

        return app;
    }
}
