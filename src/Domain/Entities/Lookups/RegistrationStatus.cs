using System.Collections.Generic;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Entities.Lookups;

public class RegistrationStatus : OrderedLookupEntity
{
    public ICollection<EventRegistration> EventRegistrations { get; set; } = new List<EventRegistration>();
}