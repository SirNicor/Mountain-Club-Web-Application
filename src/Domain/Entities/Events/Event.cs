#nullable enable
using System;
using Domain.Common;

namespace Domain.Entities.Events;

public class Event : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Program { get; set; } = string.Empty;
    public string Preparation { get; set; } = string.Empty;
    public string CancellationPolicy { get; set; } = string.Empty;
    public int EventTypeId { get; set; }
    public int DifficultyLevelId { get; set; }
    public int LocationId { get; set; }
    public DateTime EventDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime RegistrationDeadline { get; set; }
    public int MaxParticipants { get; set; }
    public int CurrentParticipants { get; set; }
    public int InstructorId { get; set; }
    public int StatusId { get; set; }
    public bool IsPublished { get; set; }
    public bool IsCancelled { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int? UpdatedByUserId { get; set; }
    public decimal Price { get; set; }
    public string? CancellationReason { get; set; }
}