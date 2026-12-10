using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities.Rbac;

[Unique(nameof(PageKey))]
public class AccessPage : BaseEntity
{
    [Required, MaxLength(100)]
    public string PageKey { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string NamePage { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string RoutePath { get; set; } = string.Empty;

    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}