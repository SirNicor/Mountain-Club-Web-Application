#nullable enable

using System;
using System.Collections.Generic;

namespace Application.Abstractions.Ports;

public sealed record AccessTokenDescriptor(
    int UserId,
    string Login,
    string Email,
    IReadOnlyList<string> Roles);

public sealed record AccessTokenResult(string Token, DateTime ExpiresAtUtc);

public interface IAccessTokenProvider
{
    AccessTokenResult CreateToken(AccessTokenDescriptor descriptor);
}