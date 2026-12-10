using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities.Content;

public class ClubContact : BaseEntity
{
    public bool IsPublic { get; set; } = false;

    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    [Required, MaxLength(50)]
    public string Type { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Value { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    [Url, MaxLength(100)]
    public string? IconUrl { get; set; }
}