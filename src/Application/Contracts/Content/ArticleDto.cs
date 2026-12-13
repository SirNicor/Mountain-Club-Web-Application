namespace Application.Contracts.Content;

public sealed record ArticleDto(
    int Id,
    string Title,
    string Slug,
    string Content,
    int SportCategoryId,
    string SportCategoryName,
    int AuthorId,
    string AuthorName,
    DateTime PublishDate,
    bool IsPublished,
    bool IsGuestVisible,
    int ViewsCount,
    DateTime CreatedAt);
