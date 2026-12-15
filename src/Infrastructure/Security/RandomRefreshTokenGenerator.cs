#nullable enable
using System;
using System.Security.Cryptography;
using Application.Abstractions.Ports;

namespace Infrastructure.Security;

public sealed class RandomRefreshTokenGenerator : IRefreshTokenGenerator
{
    private const int EntropyBytes = 64;

    public string Generate()
    {
        var bytes = RandomNumberGenerator.GetBytes(EntropyBytes);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}