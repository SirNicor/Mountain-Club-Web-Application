#nullable enable
namespace Application.Contracts.Lookups;

public sealed record CreateTagRequest(string Name, string? Slug, string Description);