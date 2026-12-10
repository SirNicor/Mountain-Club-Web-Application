using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Identity;

namespace Domain.Entities.Content;

[Unique(nameof(PageKey))]
public class PageContent : BaseEntity
{
    [Required]
    public string Content { get; set; } = string.Empty;

    public int? LastUpdatedByUserId { get; set; }
    public User? LastUpdatedByUser { get; set; }

    public DateTime LastUpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsPublished { get; set; } = false;

    [Required, MaxLength(100)]
    public string PageKey { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MetaDescription { get; set; }
}