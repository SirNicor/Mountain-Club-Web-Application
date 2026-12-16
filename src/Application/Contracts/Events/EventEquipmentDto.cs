#nullable enable
namespace Application.Contracts.Events;

public sealed record EventEquipmentDto(
    int EventId,
    int EquipmentId,
    string EquipmentName,
    int RequiredCount,
    int IssuedCount,
    int ReturnedCount,
    string? Notes);