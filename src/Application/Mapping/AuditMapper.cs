#nullable enable
using Application.Contracts.Audit;
using Domain.Entities.Audit;

namespace Application.Mapping;

public sealed class AuditMapper
{
    public AuditLogDto ToDto(AuditLog log, string? userLogin) => new AuditLogDto(
        log.Id, log.UserId, userLogin, log.Action, log.EntityType, log.EntityId,
        log.OldValues, log.NewValues, log.IpAddress, log.UserAgent, log.CreatedAt);
}