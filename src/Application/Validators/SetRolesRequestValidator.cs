#nullable enable
using Application.Contracts.Identity;
using FluentValidation;

namespace Application.Validators;

public sealed class SetRolesRequestValidator : AbstractValidator<SetRolesRequest>
{
    public SetRolesRequestValidator()
    {
        RuleFor(x => x.RoleIds).NotNull().NotEmpty();
        RuleForEach(x => x.RoleIds).GreaterThan(0);
    }
}