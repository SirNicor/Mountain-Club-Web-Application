using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Events;

namespace Domain.Entities.Lookups;

public class DifficultyLevel : LookupEntity
{
    [Range(0, int.MaxValue)]
    public int MinExperienceMonths { get; set; } = 0;

    [Required, MaxLength(100), RegularExpression(ValidationPatterns.HexColor)]
    public string ColorCode { get; set; } = string.Empty;

    public ICollection<Event> Events { get; set; } = new List<Event>();
}