namespace Application.Contracts.Events;

public sealed record ReturnEquipmentRequest(int EventId, int EquipmentId, int Count);