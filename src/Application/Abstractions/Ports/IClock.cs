#nullable enable

using System;

namespace Application.Abstractions.Ports;

public interface IClock
{
    DateTime UtcNow { get; }
}