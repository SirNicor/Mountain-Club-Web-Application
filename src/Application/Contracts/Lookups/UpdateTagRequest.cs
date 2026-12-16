#nullable enable
namespace Application.Contracts.Lookups;

public sealed record UpdateTagRequest(string Name, string? Slug, string Description);