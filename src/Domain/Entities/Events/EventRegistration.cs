using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Identity;
using Domain.Entities.Lookups;

namespace Domain.Entities.Events;

[Unique(nameof(UserId), nameof(EventId))]
public class EventRegistration : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    public int StatusId { get; set; }
    public RegistrationStatus Status { get; set; } = null!;

    public DateTime? PaymentDate { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public int? ConfirmedByUserId { get; set; }
    public User? ConfirmedByUser { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal PaymentAmount { get; set; } = 0m;

    [Required, MaxLength(50)]
    public string PaymentStatus { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string EmergencyContactName { get; set; } = string.Empty;

    [Required, MaxLength(20), Phone]
    public string EmergencyContactPhone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MedicalNotes { get; set; }

    [MaxLength(500)]
    public string? AdditionalInfo { get; set; }
}