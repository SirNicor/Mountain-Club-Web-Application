namespace Application.Contracts.Events;

public sealed record IssueEquipmentRequest(int EventId, int EquipmentId, int Count);