using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities.Events;

[Unique(nameof(EventId), nameof(EquipmentId))]
public class EventEquipment : BaseEntity, IValidatableObject
{
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    public int EquipmentId { get; set; }
    public Equipment Equipment { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int RequiredCount { get; set; }

    [Range(0, int.MaxValue)]
    public int IssuedCount { get; set; } = 0;

    [Range(0, int.MaxValue)]
    public int ReturnedCount { get; set; } = 0;

    [MaxLength(500)]
    public string? Notes { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ReturnedCount > IssuedCount)
            yield return new ValidationResult("ReturnedCount cannot exceed IssuedCount.", new[] { nameof(ReturnedCount), nameof(IssuedCount) });
    }
}