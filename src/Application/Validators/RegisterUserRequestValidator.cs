#nullable enable
using Application.Contracts.Identity;
using FluentValidation;

namespace Application.Validators;

public sealed class RegisterUserRequestValidator : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(x => x.Login).NotEmpty().Length(3, 50).Matches("^[a-zA-Z0-9_.-]+$");
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Phone).NotEmpty().Matches(@"^\+?[0-9]{10,15}$").MaximumLength(20);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(128);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Gender).NotEmpty().MaximumLength(10);
        RuleFor(x => x.ExperienceMonths).GreaterThanOrEqualTo(0);
        RuleFor(x => x.EmergencyContactName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EmergencyContactPhone).NotEmpty().Matches(@"^\+?[0-9]{10,15}$").MaximumLength(20);
        RuleFor(x => x.ConsentToPdProcessing)
            .Must(BeTrue).WithMessage("Согласие на обработку персональных данных обязательно.");
    }

    private static bool BeTrue(bool value) => value;
}