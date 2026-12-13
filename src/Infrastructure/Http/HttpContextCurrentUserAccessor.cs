using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using Application.Abstractions.Ports;
using Microsoft.AspNetCore.Http;

namespace Infrastructure.Http;

public sealed class HttpContextCurrentUserAccessor : ICurrentUserAccessor
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextCurrentUserAccessor(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public int? UserId
    {
        get
        {
            var sub = User?.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? User?.FindFirst(JwtRegisteredClaimNames.Sub)?.Value;
            return int.TryParse(sub, out var id) ? id : null;
        }
    }

    public string? Login => User?.FindFirst(ClaimTypes.Name)?.Value
                         ?? User?.FindFirst(JwtRegisteredClaimNames.UniqueName)?.Value;

    public IReadOnlyList<string> Roles
    {
        get
        {
            var rolesClaim = User?.FindFirst("roles")?.Value;
            if (string.IsNullOrEmpty(rolesClaim)) return Array.Empty<string>();
            return rolesClaim.Split(',', StringSplitOptions.RemoveEmptyEntries);
        }
    }

    public string? IpAddress => _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();
}
