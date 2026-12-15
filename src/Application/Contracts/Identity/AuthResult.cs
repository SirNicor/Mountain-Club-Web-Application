#nullable enable
using System;

namespace Application.Contracts.Identity;

public sealed record AuthResult(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    string RefreshToken,
    UserDto User);