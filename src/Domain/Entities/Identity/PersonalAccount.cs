using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Identity;

public class PersonalAccount
{
    [Key]
    public int UserId { get; set; }

    public User User { get; set; } = null!;

    public DateOnly? DateOfBirth { get; set; }

    [Range(0, int.MaxValue)]
    public int ExperienceMonths { get; set; } = 0;

    [Required, MaxLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(10)]
    public string Gender { get; set; } = string.Empty;

    [Url, MaxLength(500)]
    public string? AvatarUrl { get; set; }

    [MaxLength(1000)]
    public string? Bio { get; set; }

    [Url, MaxLength(100)]
    public string? TelegramLink { get; set; }

    [Url, MaxLength(100)]
    public string? VkLink { get; set; }

    [Required, MaxLength(100)]
    public string EmergencyContactName { get; set; } = string.Empty;

    [Required, MaxLength(20), Phone]
    public string EmergencyContactPhone { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? MedicalInfo { get; set; }
}