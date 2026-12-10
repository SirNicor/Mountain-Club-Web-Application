using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Identity;

namespace Domain.Entities.Rbac;

[Unique(nameof(UserId), nameof(RoleId))]
public class UserRole : BaseEntity
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int RoleId { get; set; }
    public Role Role { get; set; } = null!;

    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;

    public int? AssignedByUserId { get; set; }
    public User? AssignedByUser { get; set; }

    public bool IsActive { get; set; } = true;
}