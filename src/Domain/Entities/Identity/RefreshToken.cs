#nullable enable
using System;
using Domain.Common;

namespace Domain.Entities.Identity;

public class RefreshToken : BaseEntity
{
    public int UserId { get; set; }
    public DateTime ExpiryDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRevoked { get; set; }
    public DateTime? RevokedAt { get; set; }
    public int? ReplacedByTokenId { get; set; }
    public string Token { get; set; } = string.Empty;
    public string CreatedByIp { get; set; } = string.Empty;
    public string? UserAgent { get; set; }
    public string? RevokedByIp { get; set; }
    public string? RevokeReason { get; set; }
}