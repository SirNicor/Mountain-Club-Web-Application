#nullable enable

using System.Collections.Generic;

namespace Application.Abstractions.Ports;

public interface ICurrentUserAccessor
{
    bool IsAuthenticated { get; }

    int? UserId { get; }

    string? Login { get; }

    IReadOnlyList<string> Roles { get; }

    string? IpAddress { get; }
}