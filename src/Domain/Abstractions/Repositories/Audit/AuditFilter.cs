#nullable enable

using System;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Audit;

public enum AuditSortField
{
    CreatedAt,
    Action,
    EntityType
}

public sealed record AuditFilter : PagedRequest
{
    public int? UserId { get; init; }

    public string? Action { get; init; }

    public string? EntityType { get; init; }

    public int? EntityId { get; init; }

    public int? AuditLogId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public AuditSortField SortBy { get; init; } = AuditSortField.CreatedAt;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}