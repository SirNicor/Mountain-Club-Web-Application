#nullable enable
using Application.Contracts.Audit;
using Domain.Entities.Audit;

namespace Application.Mapping;

public sealed class AuditMapper
{
    public AuditLogDto ToDto(AuditLog log) =>
        new(log.Id, log.UserId, log.EntityId, log.EntityType, log.Action, log.CreatedAt, log.IpAddress);
}