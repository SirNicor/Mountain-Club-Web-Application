#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Services;
using Application.Contracts.Audit;
using Application.Mapping;
using Domain.Abstractions.Repositories.Audit;
using Domain.Abstractions.Repositories.Identity;
using Domain.Common;

namespace Application.Services;

public sealed class AuditService : IAuditService
{
    private readonly IAuditLogRepository _repository;
    private readonly IUserRepository _userRepository;
    private readonly AuditMapper _mapper;

    public AuditService(IAuditLogRepository repository, IUserRepository userRepository, AuditMapper mapper)
    {
        _repository = repository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditFilter filter, CancellationToken ct = default)
    {
        var page = await _repository.GetPagedAsync(filter, ct);

        var userIds = new HashSet<int>();
        foreach (var log in page.Items)
        {
            if (log.UserId is int uid) userIds.Add(uid);
        }

        var loginById = new Dictionary<int, string>();
        if (userIds.Count > 0)
        {
            var users = await _userRepository.GetByIdsAsync(userIds, ct);
            foreach (var user in users) loginById[user.Id] = user.Login;
        }

        var items = new List<AuditLogDto>(page.Items.Count);
        foreach (var log in page.Items)
        {
            string? login = null;
            if (log.UserId is int uid && loginById.TryGetValue(uid, out var found)) login = found;
            items.Add(_mapper.ToDto(log, login));
        }

        return new PagedResult<AuditLogDto>(items, page.TotalCount, page.Page, page.PageSize);
    }
}