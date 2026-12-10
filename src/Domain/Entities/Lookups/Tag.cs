using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Tagging;

namespace Domain.Entities.Lookups;

[Unique(nameof(Name))]
[Unique(nameof(Slug))]
public class Tag : BaseEntity
{
    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Slug { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public ICollection<ArticleTag> ArticleTags { get; set; } = new List<ArticleTag>();

    public ICollection<EventTag> EventTags { get; set; } = new List<EventTag>();
}