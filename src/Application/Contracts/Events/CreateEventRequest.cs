#nullable enable
using System;
using System.Collections.Generic;

namespace Application.Contracts.Events;

public sealed record CreateEventRequest(
    string Title,
    string Description,
    string Program,
    string Preparation,
    string CancellationPolicy,
    int EventTypeId,
    int DifficultyLevelId,
    int LocationId,
    DateTime EventDate,
    DateTime EndDate,
    DateTime RegistrationDeadline,
    int MaxParticipants,
    decimal Price,
    IReadOnlyList<int>? TagIds = null);