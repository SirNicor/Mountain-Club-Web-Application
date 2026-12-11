#nullable enable

using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Audit;

namespace Domain.Abstractions.Repositories.Audit;

public interface IAuditLogRepository
{
    Task<int> CreateAsync(AuditLog log, CancellationToken ct = default);

    Task<PagedResult<AuditLog>> GetPagedAsync(AuditFilter filter, CancellationToken ct = default);
}