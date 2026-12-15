#nullable enable
using System;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Events;

namespace Application.Validators;

public sealed class RegistrationSortFieldValidator : ISortFieldValidator<RegistrationSortField>
{
    public bool IsSupported(RegistrationSortField sortField) => Enum.IsDefined(sortField);

    public string ResolveColumn(RegistrationSortField sortField) => sortField switch
    {
        RegistrationSortField.RegistrationDate => "er.registration_date",
        RegistrationSortField.Status => "rs.display_order",
        RegistrationSortField.User => "u.login",
        _ => "er.registration_date"
    };
}