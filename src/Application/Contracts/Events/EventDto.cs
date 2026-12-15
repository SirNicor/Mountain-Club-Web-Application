#nullable enable
using System;

namespace Application.Contracts.Events;

public sealed record EventDto(
    int Id,
    string Title,
    string Description,
    string Program,
    string Preparation,
    string CancellationPolicy,
    DateTime EventDate,
    DateTime EndDate,
    DateTime RegistrationDeadline,
    int MaxParticipants,
    int CurrentParticipants,
    bool IsPublished,
    bool IsCancelled,
    decimal Price,
    string? CancellationReason,
    int EventTypeId,
    int DifficultyLevelId,
    int LocationId,
    int InstructorId,
    int StatusId,
    bool IsPast,
    bool HasAvailableSlots,
    bool IsRegistrationOpen);