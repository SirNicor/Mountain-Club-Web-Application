using System.Security.Cryptography;
using Application.Abstractions.Ports;

namespace Infrastructure.Security;

public sealed class RandomRefreshTokenGenerator : IRefreshTokenGenerator
{
    public string Generate()
    {
        var bytes = new byte[48];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}
