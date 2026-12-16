#nullable enable
namespace Application.Contracts.Lookups;

public sealed record CreateLocationRequest(
    string Name,
    string Address,
    decimal Latitude,
    decimal Longitude,
    string Description,
    string? MapUrl);