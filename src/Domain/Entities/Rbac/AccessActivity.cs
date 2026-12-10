using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities.Rbac;

[Unique(nameof(ActivityKey))]
public class AccessActivity : BaseEntity
{
    [Required, MaxLength(100)]
    public string ActivityKey { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string NameActivity { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(50), RegularExpression(ValidationPatterns.HttpMethod)]
    public string HttpMethod { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}