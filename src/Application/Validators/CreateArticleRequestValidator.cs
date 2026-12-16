#nullable enable
using Application.Contracts.Content;
using FluentValidation;

namespace Application.Validators;

public sealed class CreateArticleRequestValidator : AbstractValidator<CreateArticleRequest>
{
    public CreateArticleRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Content).NotEmpty();
        RuleFor(x => x.SportCategoryId).GreaterThan(0);
        RuleFor(x => x.MetaDescription).MaximumLength(500);
    }
}