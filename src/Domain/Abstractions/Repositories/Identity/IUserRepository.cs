#nullable enable
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Common;
using Domain.Entities.Identity;

namespace Domain.Abstractions.Repositories.Identity;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<User>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<User?> GetByLoginAsync(string login, CancellationToken ct = default);
    Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default);
    Task<bool> ExistsByLoginAsync(string login, CancellationToken ct = default);
    Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default);
    Task<PagedResult<User>> GetPagedAsync(UserFilter filter, CancellationToken ct = default);
    Task<int> CreateAsync(User user, CancellationToken ct = default);
    Task<bool> UpdateAsync(User user, CancellationToken ct = default);
    Task<bool> SetBlockedAsync(int userId, bool isBlocked, string? reason, CancellationToken ct = default);
    Task<bool> SetEmailConfirmedAsync(int userId, CancellationToken ct = default);
    Task<bool> UpdateLastLoginAsync(int userId, CancellationToken ct = default);
    Task<bool> SetApprovedAsync(int userId, int approvedByUserId, CancellationToken ct = default);
}