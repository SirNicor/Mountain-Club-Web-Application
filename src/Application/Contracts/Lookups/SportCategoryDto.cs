#nullable enable
namespace Application.Contracts.Lookups;

public sealed record SportCategoryDto(int Id, string Code, string Name, string Description, int DisplayOrder, string? IconUrl);