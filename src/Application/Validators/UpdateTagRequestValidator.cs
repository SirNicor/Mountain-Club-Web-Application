#nullable enable
using Application.Contracts.Lookups;
using FluentValidation;

namespace Application.Validators;

public sealed class UpdateTagRequestValidator : AbstractValidator<UpdateTagRequest>
{
    public UpdateTagRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Slug).MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(255);
    }
}