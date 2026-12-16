namespace Application.Contracts.Events;

public sealed record EquipmentDto(
    int Id,
    string Name,
    string Category,
    string Description,
    string Condition,
    string? ImageUrl,
    decimal RentalPricePerDay,
    int TotalCount,
    int AvailableCount,
    bool IsActive);