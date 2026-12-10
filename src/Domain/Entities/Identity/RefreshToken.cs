using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;

namespace Domain.Entities.Identity;

[Unique(nameof(Token))]
public class RefreshToken : BaseEntity, IValidatableObject
{
    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public DateTime ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsRevoked { get; set; } = false;
    public DateTime? RevokedAt { get; set; }

    public int? ReplacedByTokenId { get; set; }
    public RefreshToken? ReplacedByToken { get; set; }
    public ICollection<RefreshToken> ReplacedTokens { get; set; } = new List<RefreshToken>();

    [Required, MaxLength(500)]
    public string Token { get; set; } = string.Empty;

    [Required, MaxLength(50), RegularExpression(ValidationPatterns.IPv4OrIPv6)]
    public string CreatedByIp { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? UserAgent { get; set; }

    [MaxLength(50), RegularExpression(ValidationPatterns.IPv4OrIPv6)]
    public string? RevokedByIp { get; set; }

    [MaxLength(255)]
    public string? RevokeReason { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (ExpiryDate <= CreatedAt)
            yield return new ValidationResult("ExpiryDate must be later than CreatedAt.", new[] { nameof(ExpiryDate), nameof(CreatedAt) });
    }
}