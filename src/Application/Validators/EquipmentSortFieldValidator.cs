#nullable enable
using System;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Events;

namespace Application.Validators;

public sealed class EquipmentSortFieldValidator : ISortFieldValidator<EquipmentSortField>
{
    public bool IsSupported(EquipmentSortField sortField) => Enum.IsDefined(sortField);

    public string ResolveColumn(EquipmentSortField sortField) => sortField switch
    {
        EquipmentSortField.Name => "eq.name",
        EquipmentSortField.Category => "eq.category",
        EquipmentSortField.Condition => "eq.condition",
        EquipmentSortField.CreatedAt => "eq.created_at",
        _ => "eq.name"
    };
}