#nullable enable
using Application.Contracts.Events;
using FluentValidation;

namespace Application.Validators;

public sealed class UpdateEquipmentRequestValidator : AbstractValidator<UpdateEquipmentRequest>
{
    public UpdateEquipmentRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Category).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Condition).NotEmpty().MaximumLength(50);
        RuleFor(x => x.RentalPricePerDay).GreaterThanOrEqualTo(0);
        RuleFor(x => x.TotalCount).GreaterThanOrEqualTo(0);
    }
}