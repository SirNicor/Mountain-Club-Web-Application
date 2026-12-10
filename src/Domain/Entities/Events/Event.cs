using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Identity;
using Domain.Entities.Lookups;
using Domain.Entities.Media;
using Domain.Entities.Tagging;

namespace Domain.Entities.Events;

public class Event : BaseEntity, IValidatableObject
{
    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Required]
    public string Program { get; set; } = string.Empty;

    [Required]
    public string Preparation { get; set; } = string.Empty;

    [Required]
    public string CancellationPolicy { get; set; } = string.Empty;

    public int EventTypeId { get; set; }
    public EventType EventType { get; set; } = null!;

    public int DifficultyLevelId { get; set; }
    public DifficultyLevel DifficultyLevel { get; set; } = null!;

    public int LocationId { get; set; }
    public Location Location { get; set; } = null!;

    public DateTime EventDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime RegistrationDeadline { get; set; }

    [Range(1, int.MaxValue)]
    public int MaxParticipants { get; set; }

    [Range(0, int.MaxValue)]
    public int CurrentParticipants { get; set; } = 0;

    public int InstructorId { get; set; }
    public User Instructor { get; set; } = null!;

    public int StatusId { get; set; }
    public EventStatus Status { get; set; } = null!;

    public bool IsPublished { get; set; } = false;
    public bool IsCancelled { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedByUserId { get; set; }
    public User? UpdatedByUser { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal Price { get; set; } = 0m;

    [MaxLength(500)]
    public string? CancellationReason { get; set; }

    public ICollection<EventEquipment> EventEquipments { get; set; } = new List<EventEquipment>();
    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    public ICollection<PhotoAlbum> PhotoAlbums { get; set; } = new List<PhotoAlbum>();
    public ICollection<EventTag> EventTags { get; set; } = new List<EventTag>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate < EventDate)
            yield return new ValidationResult("EndDate must not be earlier than EventDate.", new[] { nameof(EndDate), nameof(EventDate) });
        if (RegistrationDeadline > EventDate)
            yield return new ValidationResult("RegistrationDeadline must not be later than EventDate.", new[] { nameof(RegistrationDeadline), nameof(EventDate) });
    }
}