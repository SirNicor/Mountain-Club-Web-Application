#nullable enable

using System;
using System.Collections.Generic;
using Domain.Common;

namespace Domain.Abstractions.Repositories.Content;

public enum ArticleSortField
{
    PublishDate,
    Title,
    ViewsCount
}

public sealed record ArticleFilter : PagedRequest
{
    public int? SportCategoryId { get; init; }

    public int? AuthorId { get; init; }

    public IReadOnlyList<int>? TagIds { get; init; }

    public DateTime? DateFrom { get; init; }

    public DateTime? DateTo { get; init; }

    public string? Search { get; init; }

    public bool? IsPublished { get; init; }

    public bool? IsGuestVisible { get; init; }

    public ArticleSortField SortBy { get; init; } = ArticleSortField.PublishDate;

    public SortDirection Direction { get; init; } = SortDirection.Desc;
}