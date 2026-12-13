using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Domain.Abstractions.Repositories.Identity;
using Domain.Entities.Identity;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class RefreshTokenRepository : RepositoryBase, IRefreshTokenRepository
{
    public RefreshTokenRepository(IDbSession session) : base(session) { }

    public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.refresh_token WHERE token = @token;";
        return await Session.Connection.QueryFirstOrDefaultAsync<RefreshToken>(
            new CommandDefinition(sql, new { token }, cancellationToken: ct));
    }

    public Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public async Task<int> CreateAsync(RefreshToken token, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.refresh_token (user_id, token, expiry_date, created_at, created_by_ip, is_revoked)
            VALUES (@UserId, @Token, @ExpiryDate, @CreatedAt, @CreatedByIp, @IsRevoked)
            RETURNING id;";
        return await Session.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, token, cancellationToken: ct));
    }

    public async Task<bool> RevokeAsync(int id, string revokedByIp, string? reason, int? replacedByTokenId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.refresh_token
            SET is_revoked = true, revoked_at = NOW(), revoked_by_ip = @revokedByIp,
                revoke_reason = @reason, replaced_by_token_id = @replacedByTokenId
            WHERE id = @id;";
        var affected = await Session.Connection.ExecuteAsync(
            new CommandDefinition(sql, new { id, revokedByIp, reason, replacedByTokenId }, cancellationToken: ct));
        return affected > 0;
    }

    public Task RevokeAllForUserAsync(int userId, string reason, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task DeleteExpiredAsync(CancellationToken ct = default) =>
        throw new System.NotImplementedException();
}
