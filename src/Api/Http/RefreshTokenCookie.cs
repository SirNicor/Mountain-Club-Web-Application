#nullable enable
using Microsoft.AspNetCore.Http;

namespace Api.Http;

public static class RefreshTokenCookie
{
    public const string CookieName = "mountain_club_refresh";
    public const string CookiePath = "/api/auth";

    public static CookieOptions BuildOptions() => new()
    {
        HttpOnly = true,
        Secure = true,
        SameSite = SameSiteMode.None,
        Path = CookiePath,
        IsEssential = true
    };

    public static void Clear(HttpContext http) =>
        http.Response.Cookies.Delete(CookieName, new CookieOptions { Path = CookiePath });
}