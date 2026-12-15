#nullable enable
using Application.Abstractions.Ports;
using Application.Contracts.Events;
using Domain.Entities.Events;

namespace Application.Mapping;

public sealed class EventMapper
{
    private readonly IClock _clock;

    public EventMapper(IClock clock) => _clock = clock;

    public EventDto ToDto(Event e)
    {
        var now = _clock.UtcNow;
        return new EventDto(
            e.Id, e.Title, e.Description, e.Program, e.Preparation, e.CancellationPolicy,
            e.EventDate, e.EndDate, e.RegistrationDeadline,
            e.MaxParticipants, e.CurrentParticipants,
            e.IsPublished, e.IsCancelled, e.Price, e.CancellationReason,
            e.EventTypeId, e.DifficultyLevelId, e.LocationId, e.InstructorId, e.StatusId,
            e.EventDate < now,
            e.CurrentParticipants < e.MaxParticipants && !e.IsCancelled,
            e.IsPublished && !e.IsCancelled && e.RegistrationDeadline >= now && e.EventDate > now);
    }
}