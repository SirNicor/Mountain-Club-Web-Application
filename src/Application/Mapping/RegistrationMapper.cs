#nullable enable
using Application.Contracts.Events;
using Domain.Entities.Events;

namespace Application.Mapping;

public sealed class RegistrationMapper
{
    public EventRegistrationDto ToDto(EventRegistration r, string statusName, string userLogin, string eventTitle) =>
        new(r.Id, r.UserId, userLogin, r.EventId, eventTitle, r.StatusId, statusName,
            r.RegistrationDate, r.ConfirmedAt, r.PaymentAmount, r.PaymentStatus,
            r.AttendedAt, r.MarkedByUserId);
}