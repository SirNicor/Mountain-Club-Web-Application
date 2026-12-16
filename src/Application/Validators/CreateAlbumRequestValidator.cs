#nullable enable
using Application.Contracts.Media;
using FluentValidation;

namespace Application.Validators;

public sealed class CreateAlbumRequestValidator : AbstractValidator<CreateAlbumRequest>
{
    public CreateAlbumRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.EventId).GreaterThan(0).When(x => x.EventId.HasValue);
    }
}