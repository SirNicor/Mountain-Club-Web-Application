#nullable enable
using Application.Contracts.Events;
using FluentValidation;

namespace Application.Validators;

public sealed class IssueEquipmentRequestValidator : AbstractValidator<IssueEquipmentRequest>
{
    public IssueEquipmentRequestValidator()
    {
        RuleFor(x => x.EventId).GreaterThan(0);
        RuleFor(x => x.EquipmentId).GreaterThan(0);
        RuleFor(x => x.Count).GreaterThan(0);
    }
}