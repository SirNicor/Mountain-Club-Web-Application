#nullable enable
namespace Application.Contracts.Lookups;

public sealed record EventTypeDto(int Id, string Code, string Name, string Description, string? IconUrl);