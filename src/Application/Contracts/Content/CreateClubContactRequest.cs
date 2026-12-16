#nullable enable
namespace Application.Contracts.Content;

public sealed record CreateClubContactRequest(
    string Type,
    string Value,
    string Description,
    string? IconUrl,
    bool IsPublic,
    int DisplayOrder);