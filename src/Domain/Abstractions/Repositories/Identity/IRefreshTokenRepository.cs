#nullable enable

using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Entities.Identity;

namespace Domain.Abstractions.Repositories.Identity;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default);

    Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken ct = default);

    Task<int> CreateAsync(RefreshToken token, CancellationToken ct = default);

    Task<bool> RevokeAsync(int id, string revokedByIp, string? reason, int? replacedByTokenId, CancellationToken ct = default);

    Task RevokeAllForUserAsync(int userId, string reason, CancellationToken ct = default);

    Task DeleteExpiredAsync(CancellationToken ct = default);
}