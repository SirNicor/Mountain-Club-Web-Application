#nullable enable
using Application.Contracts.Content;
using FluentValidation;

namespace Application.Validators;

public sealed class UpsertPageContentRequestValidator : AbstractValidator<UpsertPageContentRequest>
{
    public UpsertPageContentRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.MetaDescription).MaximumLength(500);
    }
}