#nullable enable

using System;

namespace Domain.Common;

public record PagedRequest
{
    public const int DefaultPageSize = 12;
    public const int MaxPageSize = 50;

    private readonly int _page = 1;
    private readonly int _pageSize = DefaultPageSize;

    public int Page
    {
        get => _page;
        init => _page = value < 1 ? 1 : value;
    }

    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = value < 1 ? DefaultPageSize : Math.Min(value, MaxPageSize);
    }

    public int Offset => (Page - 1) * PageSize;
}