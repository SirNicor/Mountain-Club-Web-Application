#nullable enable
namespace Application.Contracts.Lookups;

public sealed record UpdateLocationRequest(
    string Name,
    string Address,
    decimal Latitude,
    decimal Longitude,
    string Description,
    string? MapUrl);