#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Domain.Abstractions.Repositories.Identity;
using Domain.Common;
using Domain.Entities.Identity;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class UserRepository : RepositoryBase, IUserRepository
{
    public UserRepository(IDbSession session) : base(session) { }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE id = @id;";
        return await QueryFirstAsync<User>(sql, new { id }, ct);
    }

    public async Task<IReadOnlyList<User>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idArray = ids as int[] ?? ids.ToArray();
        if (idArray.Length == 0) return new List<User>();

        const string sql = "SELECT * FROM public.users WHERE id = ANY(string_to_array(@ids, ',')::int[]);";
        return await QueryListAsync<User>(sql, new { ids = string.Join(",", idArray) }, ct);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE email = @email;";
        return await QueryFirstAsync<User>(sql, new { email }, ct);
    }

    public async Task<User?> GetByLoginAsync(string login, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE login = @login;";
        return await QueryFirstAsync<User>(sql, new { login }, ct);
    }

    public async Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE phone = @phone;";
        return await QueryFirstAsync<User>(sql, new { phone }, ct);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.users WHERE email = @email);";
        return await ScalarAsync<bool>(sql, new { email }, ct);
    }

    public async Task<bool> ExistsByLoginAsync(string login, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.users WHERE login = @login);";
        return await ScalarAsync<bool>(sql, new { login }, ct);
    }

    public async Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.users WHERE phone = @phone);";
        return await ScalarAsync<bool>(sql, new { phone }, ct);
    }

    public Task<PagedResult<User>> GetPagedAsync(UserFilter filter, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public async Task<int> CreateAsync(User user, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.users (login, email, phone, password_hash, is_email_confirmed, is_blocked, created_at)
            VALUES (@Login, @Email, @Phone, @PasswordHash, @IsEmailConfirmed, @IsBlocked, @CreatedAt)
            RETURNING id;";

        try
        {
            return await ScalarAsync<int>(sql, user, ct);
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public Task<bool> UpdateAsync(User user, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> SetBlockedAsync(int userId, bool isBlocked, string? reason, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public Task<bool> SetEmailConfirmedAsync(int userId, CancellationToken ct = default) =>
        throw new NotImplementedException();

    public async Task<bool> UpdateLastLoginAsync(int userId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.users SET last_login_at = now() WHERE id = @userId;";

        try
        {
            var affected = await ExecuteAsync(sql, new { userId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }

    public async Task<bool> SetApprovedAsync(int userId, int approvedByUserId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.users
            SET is_approved = true,
                approved_at = now(),
                approved_by_user_id = @approvedByUserId
            WHERE id = @userId AND is_approved = false;";

        try
        {
            var affected = await ExecuteAsync(sql, new { userId, approvedByUserId }, ct);
            return affected > 0;
        }
        catch (PostgresException ex)
        {
            throw SqlErrorTranslator.Translate(ex);
        }
    }
}