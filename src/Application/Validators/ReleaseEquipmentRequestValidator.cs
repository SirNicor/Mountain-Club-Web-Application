#nullable enable
using Application.Contracts.Events;
using FluentValidation;

namespace Application.Validators;

public sealed class ReleaseEquipmentRequestValidator : AbstractValidator<ReleaseEquipmentRequest>
{
    public ReleaseEquipmentRequestValidator()
    {
        RuleFor(x => x.EventId).GreaterThan(0);
        RuleFor(x => x.EquipmentId).GreaterThan(0);
        RuleFor(x => x.Count).GreaterThan(0);
    }
}