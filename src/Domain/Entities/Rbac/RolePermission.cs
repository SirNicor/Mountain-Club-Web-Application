using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities.Rbac;

[Unique(nameof(RoleId), nameof(AccessPageId), nameof(AccessActivityId))]
public class RolePermission : BaseEntity
{
    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public int AccessPageId { get; set; }
    public AccessPage AccessPage { get; set; } = null!;

    public int AccessActivityId { get; set; }
    public AccessActivity AccessActivity { get; set; } = null!;

    public bool IsActive { get; set; } = true;
}