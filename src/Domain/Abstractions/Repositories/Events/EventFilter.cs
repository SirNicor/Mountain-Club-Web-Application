#nullable enable

using System;
using System.Collections.Generic;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Events;

public enum EventSortField
{
    EventDate,
    Title,
    Price,
    DifficultyLevel,
    CreatedAt
}

public sealed record EventFilter : PagedRequest
{
    public int? EventTypeId { get; init; }

    public int? DifficultyLevelId { get; init; }

    public int? StatusId { get; init; }

    public int? SportCategoryId { get; init; }

    public int? LocationId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public string? Search { get; init; }

    public IReadOnlyList<int>? TagIds { get; init; }

    public bool? OnlyPublished { get; init; }

    public EventSortField SortBy { get; init; } = EventSortField.EventDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}