using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Content;

namespace Domain.Entities.Lookups;

public class SportCategory : OrderedLookupEntity
{
    [Url, MaxLength(500)]
    public string? IconUrl { get; set; }

    public ICollection<Article> Articles { get; set; } = new List<Article>();
}