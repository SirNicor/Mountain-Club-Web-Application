#nullable enable
using Application.Contracts.Content;
using Domain.Entities.Content;

namespace Application.Mapping;

public sealed class ArticleMapper
{
    public ArticleDto ToDto(Article a, string sportCategoryName, string authorName) =>
        new(a.Id, a.Title, a.Slug, a.Content, a.SportCategoryId, sportCategoryName,
            a.AuthorId, authorName, a.PublishDate, a.IsPublished, a.IsGuestVisible,
            a.ViewsCount, a.CreatedAt);
}