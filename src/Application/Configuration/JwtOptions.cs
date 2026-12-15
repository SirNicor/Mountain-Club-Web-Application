#nullable enable
namespace Application.Configuration;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public const string PlaceholderSecret = "change-me-in-production-min-32-chars-secret-key";
    public const int MinSecretLength = 32;

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int AccessTokenLifetimeMinutes { get; set; } = 15;
    public int RefreshTokenLifetimeHours { get; set; } = 8;
}