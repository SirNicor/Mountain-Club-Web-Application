#nullable enable
using System;

namespace Application.Contracts.Identity;

public sealed record TokenResponseDto(
    string AccessToken,
    DateTime AccessTokenExpiresAtUtc,
    UserDto User);