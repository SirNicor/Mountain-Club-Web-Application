namespace Application.Contracts.Events;

public sealed record CreateRegistrationRequest(
    int EventId,
    string EmergencyContactName,
    string EmergencyContactPhone,
    string? MedicalNotes,
    string? AdditionalInfo);
