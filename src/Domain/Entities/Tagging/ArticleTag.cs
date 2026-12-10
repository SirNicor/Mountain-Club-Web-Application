using Domain.Common;
using Domain.Entities.Content;
using Domain.Entities.Lookups;

namespace Domain.Entities.Tagging;

[CompositeKey(nameof(ArticleId), nameof(TagId))]
public class ArticleTag
{
    public int ArticleId { get; set; }
    public Article Article { get; set; } = null!;

    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}