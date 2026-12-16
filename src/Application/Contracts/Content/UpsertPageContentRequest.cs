#nullable enable
namespace Application.Contracts.Content;

public sealed record UpsertPageContentRequest(string Title, string Content, string? MetaDescription, bool IsPublished);