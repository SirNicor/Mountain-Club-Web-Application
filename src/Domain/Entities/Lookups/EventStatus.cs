using System.Collections.Generic;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Entities.Lookups;

public class EventStatus : OrderedLookupEntity
{
    public ICollection<Event> Events { get; set; } = new List<Event>();
}