#nullable enable
using Application.Contracts.Content;
using FluentValidation;

namespace Application.Validators;

public sealed class UpdateClubContactRequestValidator : AbstractValidator<UpdateClubContactRequest>
{
    public UpdateClubContactRequestValidator()
    {
        RuleFor(x => x.Type).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Value).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(255);
        RuleFor(x => x.IconUrl).MaximumLength(100);
        RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
    }
}