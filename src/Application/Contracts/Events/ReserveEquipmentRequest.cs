namespace Application.Contracts.Events;

public sealed record ReserveEquipmentRequest(int EventId, int EquipmentId, int Count);