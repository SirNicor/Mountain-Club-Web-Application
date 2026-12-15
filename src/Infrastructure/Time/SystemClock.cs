#nullable enable
using System;
using Application.Abstractions.Ports;

namespace Infrastructure.Time;

public sealed class SystemClock : IClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}