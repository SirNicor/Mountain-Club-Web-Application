#nullable enable

using Domain.Common;

namespace Domain.Abstractions.Repositories.Events;

public enum EquipmentSortField
{
    Name,
    Category,
    Condition,
    CreatedAt
}

public sealed record EquipmentFilter : PagedRequest
{
    public string? Search { get; init; }

    public string? Category { get; init; }

    public string? Condition { get; init; }

    public bool? IsActive { get; init; }

    public EquipmentSortField SortBy { get; init; } = EquipmentSortField.Name;

    public SortDirection Direction { get; init; } = SortDirection.Asc;
}