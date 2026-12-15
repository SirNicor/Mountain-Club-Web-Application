#nullable enable
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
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

    private static string HashToken(string rawToken) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawToken))).ToLowerInvariant();

    public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, user_id, expiry_date, created_at, is_revoked, revoked_at,
                   replaced_by_token_id, token, created_by_ip, user_agent, revoked_by_ip, revoke_reason
            FROM public.refresh_token
            WHERE token = @hash;";
        return await QueryFirstAsync<RefreshToken>(sql, new { hash = HashToken(token) }, ct);
    }

    public async Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(int userId, CancellationToken ct = default)
    {
        const string sql = @"
            SELECT id, user_id, expiry_date, created_at, is_revoked, revoked_at,
                   replaced_by_token_id, token, created_by_ip, user_agent, revoked_by_ip, revoke_reason
            FROM public.refresh_token
            WHERE user_id = @userId
              AND is_revoked = false
              AND expiry_date > now();";
        return await QueryListAsync<RefreshToken>(sql, new { userId }, ct);
    }

    public async Task<int> CreateAsync(RefreshToken token, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.refresh_token (user_id, token, expiry_date, created_at, created_by_ip, user_agent, is_revoked)
            VALUES (@UserId, @Token, @ExpiryDate, @CreatedAt, @CreatedByIp, @UserAgent, @IsRevoked)
            RETURNING id;";

        try
        {
            return await ScalarAsync<int>(sql, new
            {
                token.UserId,
                Token = HashToken(token.Token),
                token.ExpiryDate,
                token.CreatedAt,
                token.CreatedByIp,
                token.UserAgent,
                token.IsRevoked
            }, ct);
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
            SET is_revoked = true, revoked_at = now(), revoked_by_ip = @revokedByIp,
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

    public async Task RevokeAllForUserAsync(int userId, string reason, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.refresh_token
            SET is_revoked = true, revoked_at = now(), revoke_reason = @reason
            WHERE user_id = @userId AND is_revoked = false;";

        try
        {
            await ExecuteAsync(sql, new { userId, reason }, ct);
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public async Task DeleteExpiredAsync(CancellationToken ct = default)
    {
        const string sql = "DELETE FROM public.refresh_token WHERE expiry_date < now();";

        try
        {
            await ExecuteAsync(sql, null, ct);
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }
}