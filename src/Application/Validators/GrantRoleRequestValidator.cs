#nullable enable
using Application.Contracts.Identity;
using FluentValidation;

namespace Application.Validators;

public sealed class GrantRoleRequestValidator : AbstractValidator<GrantRoleRequest>
{
    public GrantRoleRequestValidator()
    {
        RuleFor(x => x.RoleId).GreaterThan(0);
    }
}