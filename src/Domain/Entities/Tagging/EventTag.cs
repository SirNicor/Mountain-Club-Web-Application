using Domain.Common;
using Domain.Entities.Events;
using Domain.Entities.Lookups;

namespace Domain.Entities.Tagging;

[CompositeKey(nameof(EventId), nameof(TagId))]
public class EventTag
{
    public int EventId { get; set; }
    public Event Event { get; set; } = null!;

    public int TagId { get; set; }
    public Tag Tag { get; set; } = null!;
}