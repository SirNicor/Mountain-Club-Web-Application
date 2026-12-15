#nullable enable
using Microsoft.AspNetCore.Http;

namespace Api.Http;

public static class HttpContextExtensions
{
    public static string? GetClientIp(this HttpContext http) =>
        http.Connection.RemoteIpAddress?.ToString();

    public static string? GetUserAgent(this HttpContext http) =>
        http.Request.Headers["User-Agent"].ToString();
}