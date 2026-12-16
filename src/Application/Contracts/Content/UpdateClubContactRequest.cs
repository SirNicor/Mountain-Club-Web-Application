#nullable enable
namespace Application.Contracts.Content;

public sealed record UpdateClubContactRequest(
    string Type,
    string Value,
    string Description,
    string? IconUrl,
    bool IsPublic,
    bool IsActive,
    int DisplayOrder);