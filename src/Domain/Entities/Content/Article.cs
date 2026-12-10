using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Identity;
using Domain.Entities.Lookups;
using Domain.Entities.Tagging;

namespace Domain.Entities.Content;

[Unique(nameof(Slug))]
public class Article : BaseEntity
{
    [Required]
    public string Content { get; set; } = string.Empty;

    public int SportCategoryId { get; set; }
    public SportCategory SportCategory { get; set; } = null!;

    public int AuthorId { get; set; }
    public User Author { get; set; } = null!;

    public DateTime PublishDate { get; set; }
    public bool IsPublished { get; set; } = false;
    public bool IsGuestVisible { get; set; } = false;

    [Range(0, int.MaxValue)]
    public int ViewsCount { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Slug { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MetaDescription { get; set; }

    public ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();
}