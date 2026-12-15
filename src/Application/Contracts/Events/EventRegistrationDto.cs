#nullable enable
using System;

namespace Application.Contracts.Events;

public sealed record EventRegistrationDto(
    int Id,
    int UserId,
    string UserLogin,
    int EventId,
    string EventTitle,
    int StatusId,
    string StatusName,
    DateTime RegistrationDate,
    DateTime? ConfirmedAt,
    decimal PaymentAmount,
    string PaymentStatus,
    DateTime? AttendedAt,
    int? MarkedByUserId);