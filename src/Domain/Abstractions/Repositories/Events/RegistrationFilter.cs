#nullable enable

using System;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Events;

public enum RegistrationSortField
{
    RegistrationDate,
    Status,
    User
}

public sealed record RegistrationFilter : PagedRequest
{
    public int? StatusId { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public RegistrationSortField SortBy { get; init; } = RegistrationSortField.RegistrationDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}