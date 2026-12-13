using System.ComponentModel.DataAnnotations;

namespace Domain.Common;

[Unique(nameof(Code))]
public abstract class LookupEntity : BaseEntity
{
    [Required, MaxLength(50)]
    public string Code { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;
}
