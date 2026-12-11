#nullable enable

using Domain.Common;

namespace Domain.Abstractions.Repositories.Identity;

public enum UserSortField
{
    Login,
    Email,
    CreatedAt,
    LastLoginAt
}

public sealed record UserFilter : PagedRequest
{
    public string? Search { get; init; }

    public int? RoleId { get; init; }

    public bool? IsBlocked { get; init; }

    public bool? IsEmailConfirmed { get; init; }

    public UserSortField SortBy { get; init; } = UserSortField.CreatedAt;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}