#nullable enable
using System;
using System.Security.Claims;
using System.Text;
using Application.Configuration;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Api.Extensions;

public static class JwtServiceCollectionExtensions
{
    public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(JwtOptions.SectionName);
        var jwtOptions = section.Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT configuration section 'Jwt' is missing.");

        if (string.IsNullOrWhiteSpace(jwtOptions.Secret))
            throw new InvalidOperationException(
                "Jwt:Secret is empty. Provide it via environment variable 'Jwt__Secret' or user-secrets.");

        if (jwtOptions.Secret.Length < JwtOptions.MinSecretLength)
            throw new InvalidOperationException(
                $"Jwt:Secret must be at least {JwtOptions.MinSecretLength} characters long.");

        if (string.Equals(jwtOptions.Secret, JwtOptions.PlaceholderSecret, StringComparison.Ordinal))
            throw new InvalidOperationException(
                "Jwt:Secret equals the repository placeholder. Generate a unique secret.");

        if (jwtOptions.AccessTokenLifetimeMinutes <= 0)
            throw new InvalidOperationException("Jwt:AccessTokenLifetimeMinutes must be positive.");

        if (jwtOptions.RefreshTokenLifetimeHours <= 0)
            throw new InvalidOperationException("Jwt:RefreshTokenLifetimeHours must be positive.");

        services.Configure<JwtOptions>(section);

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(bearer =>
            {
                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
                    NameClaimType = ClaimTypes.Name,
                    RoleClaimType = ClaimTypes.Role
                };
            });

        services.AddAuthorization();

        return services;
    }
}