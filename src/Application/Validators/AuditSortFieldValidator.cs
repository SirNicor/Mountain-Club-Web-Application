#nullable enable
using System;
using Application.Abstractions.Ports;
using Domain.Abstractions.Repositories.Audit;

namespace Application.Validators;

public sealed class AuditSortFieldValidator : ISortFieldValidator<AuditSortField>
{
    public bool IsSupported(AuditSortField sortField) => Enum.IsDefined(sortField);

    public string ResolveColumn(AuditSortField sortField) => sortField switch
    {
        AuditSortField.CreatedAt => "al.created_at",
        AuditSortField.Action => "al.action",
        AuditSortField.EntityType => "al.entity_type",
        _ => "al.created_at"
    };
}