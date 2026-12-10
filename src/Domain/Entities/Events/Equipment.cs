using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities.Events;

public class Equipment : BaseEntity, IValidatableObject
{
    [Range(0, int.MaxValue)]
    public int TotalCount { get; set; } = 0;

    [Range(0, int.MaxValue)]
    public int AvailableCount { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    [Required, MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Category { get; set; } = string.Empty;

    [Required, MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string Condition { get; set; } = string.Empty;

    [Url, MaxLength(500)]
    public string? ImageUrl { get; set; }

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal RentalPricePerDay { get; set; } = 0m;

    public ICollection<EventEquipment> EventEquipments { get; set; } = new List<EventEquipment>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (AvailableCount > TotalCount)
            yield return new ValidationResult("AvailableCount cannot exceed TotalCount.", new[] { nameof(AvailableCount), nameof(TotalCount) });
    }
}