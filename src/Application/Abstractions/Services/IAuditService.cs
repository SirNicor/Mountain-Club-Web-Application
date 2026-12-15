#nullable enable
using System.Threading;
using System.Threading.Tasks;
using Application.Contracts.Audit;
using Domain.Abstractions.Repositories.Audit;
using Domain.Common;

namespace Application.Abstractions.Services;

public interface IAuditService
{
    Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditFilter filter, CancellationToken ct = default);
}