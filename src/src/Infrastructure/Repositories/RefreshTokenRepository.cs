#nullable enable
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Identity;
using Domain.Entities.Identity;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class RefreshTokenRepository : RepositoryBase, IRefreshTokenRepository
{
    public RefreshTokenRepository(IDbSession session) : base(session) { }

    public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.refresh_token WHERE token = @token;";
        return await QueryFirstAsync<RefreshToken>(sql, new { token }, ct);
    }

    public Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public async Task<int> CreateAsync(RefreshToken token, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.refresh_token (user_id, token, expiry_date, created_at, created_by_ip, is_revoked)
            VALUES (@UserId, @Token, @ExpiryDate, @CreatedAt, @CreatedByIp, @IsRevoked)
            RETURNING id;";

        try
        {
            return await ScalarAsync<int>(sql, token, ct);
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public async Task<bool> RevokeAsync(int id, string revokedByIp, string? reason, int? replacedByTokenId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.refresh_token
            SET is_revoked = true, revoked_at = NOW(), revoked_by_ip = @revokedByIp,
                revoke_reason = @reason, replaced_by_token_id = @replacedByTokenId
            WHERE id = @id;";

        try
        {
            var affected = await ExecuteAsync(sql, new { id, revokedByIp, reason, replacedByTokenId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public Task RevokeAllForUserAsync(int userId, string reason, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task DeleteExpiredAsync(CancellationToken ct = default) =>
        throw new NotImplementedException();
}