using System.ComponentModel.DataAnnotations;

namespace Domain.Common;

public abstract class OrderedLookupEntity : LookupEntity
{
    [Range(0, int.MaxValue)]
    public int DisplayOrder { get; set; } = 0;
}