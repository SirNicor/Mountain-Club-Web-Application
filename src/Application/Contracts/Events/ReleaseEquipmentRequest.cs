namespace Application.Contracts.Events;

public sealed record ReleaseEquipmentRequest(int EventId, int EquipmentId, int Count);