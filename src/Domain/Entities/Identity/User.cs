#nullable enable
using System;
using Domain.Common;

namespace Domain.Entities.Identity;

public class User : BaseEntity
{
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
    public bool IsEmailConfirmed { get; set; }
    public bool IsBlocked { get; set; }
    public DateTime? BlockedAt { get; set; }
    public string Login { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? EmailConfirmationToken { get; set; }
    public string? BlockReason { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public int? ApprovedByUserId { get; set; }
    public bool ConsentToPdProcessing { get; set; }
    public DateTime? ConsentGivenAt { get; set; }
}