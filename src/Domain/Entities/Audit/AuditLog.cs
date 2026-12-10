using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Identity;

namespace Domain.Entities.Audit;

public class AuditLog : BaseEntity
{
    public int? UserId { get; set; }
    public User? User { get; set; }

    public int? EntityId { get; set; }

    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(50)]
    public string Action { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string EntityType { get; set; } = string.Empty;

    [MaxLength(50), RegularExpression(ValidationPatterns.IPv4OrIPv6)]
    public string? IpAddress { get; set; }

    [MaxLength(500)]
    public string? UserAgent { get; set; }
}