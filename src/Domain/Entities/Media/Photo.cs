using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Identity;

namespace Domain.Entities.Media;

public class Photo : BaseEntity
{
    public int AlbumId { get; set; }
    public PhotoAlbum Album { get; set; } = null!;

    [Range(typeof(long), "1", "9223372036854775807")]
    public long FileSize { get; set; }

    [Range(1, int.MaxValue)]
    public int Width { get; set; }

    [Range(1, int.MaxValue)]
    public int Height { get; set; }

    public DateTime UploadDate { get; set; } = DateTime.UtcNow;

    [Range(0, int.MaxValue)]
    public int SortOrder { get; set; } = 0;

    public bool IsCover { get; set; } = false;

    public int UploadedByUserId { get; set; }
    public User UploadedByUser { get; set; } = null!;

    [Required, MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? ThumbnailPath { get; set; }

    [Required, MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string FileType { get; set; } = string.Empty;
}