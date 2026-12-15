#nullable enable
using System;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Events;

namespace Application.Validators;

public sealed class EventSortFieldValidator : ISortFieldValidator<EventSortField>
{
    public bool IsSupported(EventSortField sortField) => Enum.IsDefined(sortField);

    public string ResolveColumn(EventSortField sortField) => sortField switch
    {
        EventSortField.EventDate => "e.event_date",
        EventSortField.Title => "e.title",
        EventSortField.Price => "e.price",
        EventSortField.DifficultyLevel => "dl.min_experience_months",
        EventSortField.CreatedAt => "e.created_at",
        _ => "e.event_date"
    };
}