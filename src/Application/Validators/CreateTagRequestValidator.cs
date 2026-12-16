#nullable enable
using Application.Contracts.Lookups;
using FluentValidation;

namespace Application.Validators;

public sealed class CreateTagRequestValidator : AbstractValidator<CreateTagRequest>
{
    public CreateTagRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Slug).MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(255);
    }
}