#nullable enable
using System;

namespace Application.Contracts.Content;

public sealed record PageContentDto(
    int Id,
    string PageKey,
    string Title,
    string Content,
    string? MetaDescription,
    bool IsPublished,
    DateTime LastUpdatedAt,
    int? LastUpdatedByUserId);