#nullable enable
namespace Application.Contracts.Events;

public sealed record CreateEquipmentRequest(
    string Name,
    string Category,
    string Description,
    string Condition,
    string? ImageUrl,
    decimal RentalPricePerDay,
    int TotalCount);