#nullable enable
using System;
using Domain.Common;

namespace Domain.Entities.Events;

public class EventRegistration : BaseEntity
{
    public int UserId { get; set; }
    public int EventId { get; set; }
    public DateTime RegistrationDate { get; set; }
    public int StatusId { get; set; }
    public DateTime? PaymentDate { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public int? ConfirmedByUserId { get; set; }
    public decimal PaymentAmount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string? MedicalNotes { get; set; }
    public string? AdditionalInfo { get; set; }
    public DateTime? AttendedAt { get; set; }
    public int? MarkedByUserId { get; set; }
}