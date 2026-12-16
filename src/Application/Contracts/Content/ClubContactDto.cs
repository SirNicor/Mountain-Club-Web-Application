#nullable enable
namespace Application.Contracts.Content;

public sealed record ClubContactDto(
    int Id,
    string Type,
    string Value,
    string Description,
    string? IconUrl,
    bool IsPublic,
    bool IsActive,
    int DisplayOrder);