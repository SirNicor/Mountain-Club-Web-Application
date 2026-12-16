#nullable enable
using System;

namespace Application.Contracts.Audit;

public sealed record AuditLogDto(
    int Id,
    int? UserId,
    string? UserLogin,
    string Action,
    string EntityType,
    int? EntityId,
    string? OldValues,
    string? NewValues,
    string? IpAddress,
    string? UserAgent,
    DateTime CreatedAt);