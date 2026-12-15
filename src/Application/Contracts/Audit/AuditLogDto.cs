#nullable enable
using System;

namespace Application.Contracts.Audit;

public sealed record AuditLogDto(
    int Id,
    int? UserId,
    int? EntityId,
    string EntityType,
    string Action,
    DateTime CreatedAt,
    string? IpAddress);