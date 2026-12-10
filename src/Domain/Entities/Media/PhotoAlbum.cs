using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Domain.Common;
using Domain.Entities.Events;
using Domain.Entities.Identity;

namespace Domain.Entities.Media;

public class PhotoAlbum : BaseEntity
{
    public int? EventId { get; set; }
    public Event? Event { get; set; }

    public DateTime UploadDate { get; set; } = DateTime.UtcNow;
    public bool IsPublished { get; set; } = false;
    public bool IsPublic { get; set; } = false;

    public int CreatedByUserId { get; set; }
    public User CreatedByUser { get; set; } = null!;

    [Range(0, int.MaxValue)]
    public int PhotosCount { get; set; } = 0;

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    [Url, MaxLength(500)]
    public string? CoverPhotoUrl { get; set; }

    public ICollection<Photo> Photos { get; set; } = new List<Photo>();
}