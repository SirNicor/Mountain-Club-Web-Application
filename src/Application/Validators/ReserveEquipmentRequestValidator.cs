#nullable enable
using Application.Contracts.Events;
using FluentValidation;

namespace Application.Validators;

public sealed class ReserveEquipmentRequestValidator : AbstractValidator<ReserveEquipmentRequest>
{
    public ReserveEquipmentRequestValidator()
    {
        RuleFor(x => x.EventId).GreaterThan(0);
        RuleFor(x => x.EquipmentId).GreaterThan(0);
        RuleFor(x => x.Count).GreaterThan(0);
    }
}