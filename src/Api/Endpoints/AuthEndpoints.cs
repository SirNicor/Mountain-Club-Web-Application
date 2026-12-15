#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Api.Filters;
using Api.Http;
using Application.Abstractions.Services;
using Application.Contracts.Identity;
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
        }).AddEndpointFilter<ValidationFilter<RegisterUserRequest>>();

        app.MapPost("/api/auth/login", async (
            LoginRequest request,
            IAuthenticationService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var result = await service.LoginAsync(
                request.LoginOrEmail,
                request.Password,
                http.GetClientIp(),
                http.GetUserAgent(),
                ct);

            http.Response.Cookies.Append(
                RefreshTokenCookie.CookieName,
                result.RefreshToken,
                RefreshTokenCookie.BuildOptions());

            return Results.Ok(new TokenResponseDto(
                result.AccessToken,
                result.AccessTokenExpiresAtUtc,
                result.User));
        }).AddEndpointFilter<ValidationFilter<LoginRequest>>();

        app.MapPost("/api/auth/refresh", async (
            IAuthenticationService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var raw = http.Request.Cookies[RefreshTokenCookie.CookieName];
            if (string.IsNullOrWhiteSpace(raw))
                return Results.Unauthorized();

            var result = await service.RefreshAsync(raw, http.GetClientIp(), http.GetUserAgent(), ct);

            http.Response.Cookies.Append(
                RefreshTokenCookie.CookieName,
                result.RefreshToken,
                RefreshTokenCookie.BuildOptions());

            return Results.Ok(new TokenResponseDto(
                result.AccessToken,
                result.AccessTokenExpiresAtUtc,
                result.User));
        });

        app.MapPost("/api/auth/logout", async (
            IAuthenticationService service,
            HttpContext http,
            CancellationToken ct) =>
        {
            var raw = http.Request.Cookies[RefreshTokenCookie.CookieName];
            if (!string.IsNullOrWhiteSpace(raw))
                await service.LogoutAsync(raw, http.GetClientIp(), ct);

            RefreshTokenCookie.Clear(http);
            return Results.Ok();
        });

        return app;
    }
}