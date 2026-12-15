#nullable enable
using Application.Contracts.Events;
using FluentValidation;

namespace Application.Validators;

public sealed class CreateRegistrationRequestValidator : AbstractValidator<CreateRegistrationRequest>
{
    public CreateRegistrationRequestValidator()
    {
        RuleFor(x => x.EventId).GreaterThan(0);
        RuleFor(x => x.EmergencyContactName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EmergencyContactPhone).NotEmpty().Matches(@"^\+?[0-9]{10,15}$").MaximumLength(20);
        RuleFor(x => x.MedicalNotes).MaximumLength(500);
        RuleFor(x => x.AdditionalInfo).MaximumLength(500);
    }
}