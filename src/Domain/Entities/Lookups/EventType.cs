using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Entities.Lookups;

public class EventType : LookupEntity
{
    [Url, MaxLength(100)]
    public string? IconUrl { get; set; }

    public ICollection<Event> Events { get; set; } = new List<Event>();
}