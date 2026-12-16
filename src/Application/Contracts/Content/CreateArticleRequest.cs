#nullable enable
using System.Collections.Generic;

namespace Application.Contracts.Content;

public sealed record CreateArticleRequest(
    string Title,
    string Content,
    int SportCategoryId,
    bool IsGuestVisible,
    string? MetaDescription,
    IReadOnlyList<int>? TagIds = null);