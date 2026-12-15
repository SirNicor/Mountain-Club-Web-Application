#nullable enable
using System;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Identity;

namespace Application.Validators;

public sealed class UserSortFieldValidator : ISortFieldValidator<UserSortField>
{
    public bool IsSupported(UserSortField sortField) => Enum.IsDefined(sortField);

    public string ResolveColumn(UserSortField sortField) => sortField switch
    {
        UserSortField.Login => "u.login",
        UserSortField.Email => "u.email",
        UserSortField.CreatedAt => "u.created_at",
        UserSortField.LastLoginAt => "u.last_login_at",
        _ => "u.created_at"
    };
}