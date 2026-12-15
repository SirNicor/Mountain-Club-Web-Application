#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Services;
using Application.Contracts.Audit;
using Application.Mapping;
using Domain.Abstractions.Repositories.Audit;
using Domain.Common;

namespace Application.Services;

public sealed class AuditService : IAuditService
{
    private readonly IAuditLogRepository _repository;
    private readonly AuditMapper _mapper;

    public AuditService(IAuditLogRepository repository, AuditMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditFilter filter, CancellationToken ct = default)
    {
        var page = await _repository.GetPagedAsync(filter, ct);
        var items = new List<AuditLogDto>(page.Items.Count);
        foreach (var log in page.Items) items.Add(_mapper.ToDto(log));
        return new PagedResult<AuditLogDto>(items, page.TotalCount, page.Page, page.PageSize);
    }
}