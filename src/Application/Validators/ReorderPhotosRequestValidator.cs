#nullable enable
using System.Linq;
using Application.Contracts.Media;
using FluentValidation;

namespace Application.Validators;

public sealed class ReorderPhotosRequestValidator : AbstractValidator<ReorderPhotosRequest>
{
    public ReorderPhotosRequestValidator()
    {
        RuleFor(x => x.PhotoIds).NotEmpty();
        RuleFor(x => x.PhotoIds)
            .Must(ids => ids.Distinct().Count() == ids.Count)
            .WithMessage("Список фото не должен содержать дубликаты.");
    }
}