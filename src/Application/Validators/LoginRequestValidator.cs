#nullable enable
using Application.Contracts.Identity;
using FluentValidation;

namespace Application.Validators;

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(x => x.LoginOrEmail).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Password).NotEmpty();
    }
}