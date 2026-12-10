using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Audit;
using Domain.Entities.Content;
using Domain.Entities.Events;
using Domain.Entities.Media;
using Domain.Entities.Rbac;

namespace Domain.Entities.Identity;

[Unique(nameof(Login))]
[Unique(nameof(Email))]
public class User : BaseEntity
{
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginAt { get; set; }
    public bool IsEmailConfirmed { get; set; } = false;
    public bool IsBlocked { get; set; } = false;
    public DateTime? BlockedAt { get; set; }

    [Required, MaxLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required, MaxLength(255), EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(20), Phone]
    public string Phone { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? EmailConfirmationToken { get; set; }

    [MaxLength(255)]
    public string? BlockReason { get; set; }

    public PersonalAccount? PersonalAccount { get; set; }
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<Article> AuthoredArticles { get; set; } = new List<Article>();
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<UserRole> AssignedUserRoles { get; set; } = new List<UserRole>();
    public ICollection<Event> InstructorEvents { get; set; } = new List<Event>();
    public ICollection<Event> CreatedEvents { get; set; } = new List<Event>();
    public ICollection<Event> UpdatedEvents { get; set; } = new List<Event>();
    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
    public ICollection<EventRegistration> ConfirmedRegistrations { get; set; } = new List<EventRegistration>();
    public ICollection<PhotoAlbum> CreatedAlbums { get; set; } = new List<PhotoAlbum>();
    public ICollection<Photo> UploadedPhotos { get; set; } = new List<Photo>();
    public ICollection<PageContent> UpdatedPageContents { get; set; } = new List<PageContent>();
    public ICollection<AuditLog> AuditEntries { get; set; } = new List<AuditLog>();
}