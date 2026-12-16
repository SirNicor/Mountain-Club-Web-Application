#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Dapper;
using Domain.Abstractions.Repositories.Identity;
using Domain.Common;
using Domain.Entities.Identity;
using Infrastructure.Abstractions;
using Infrastructure.Data;
using Npgsql;

namespace Infrastructure.Repositories;

public sealed class UserRepository : RepositoryBase, IUserRepository
{
    private readonly ISortFieldValidator<UserSortField> _sortValidator;

    public UserRepository(IDbSession session, ISortFieldValidator<UserSortField> sortValidator)
        : base(session)
    {
        _sortValidator = sortValidator;
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE id = @id;";
        return await QueryFirstAsync<User>(sql, new { id }, ct);
    }

    public async Task<IReadOnlyList<User>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idArray = ids as int[] ?? ids.ToArray();
        if (idArray.Length == 0) return Array.Empty<User>();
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

    public async Task<PagedResult<User>> GetPagedAsync(UserFilter filter, CancellationToken ct = default)
    {
        var (where, parameters) = BuildWhere(filter);
        var direction = filter.Direction == SortDirection.Asc ? "ASC" : "DESC";
        var column = _sortValidator.ResolveColumn(filter.SortBy);

        var sql = $@"
            SELECT u.*, COUNT(*) OVER()::int AS total_count
            FROM public.users u
            LEFT JOIN public.personal_account pa ON pa.user_id = u.id
            {where}
            ORDER BY {column} {direction}, u.id ASC
            LIMIT @PageSize OFFSET @Offset;";

        var rows = await QueryListAsync<UserRow>(sql, parameters, ct);
        var total = rows.Count > 0 ? rows[0].TotalCount : 0;
        return new PagedResult<User>(rows, total, filter.Page, filter.PageSize);
    }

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

    public async Task<bool> UpdateAsync(User user, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.users
            SET login = @Login, email = @Email, phone = @Phone
            WHERE id = @Id;";
        try { return await ExecuteAsync(sql, user, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

    public async Task<bool> SetBlockedAsync(int userId, bool isBlocked, string? reason, CancellationToken ct = default)
    {
        if (isBlocked)
        {
            const string sql = @"
                UPDATE public.users
                SET is_blocked = true, blocked_at = now(), block_reason = @reason
                WHERE id = @userId AND is_blocked = false;";
            try { return await ExecuteAsync(sql, new { userId, reason }, ct) > 0; }
            catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
        }
        else
        {
            const string sql = @"
                UPDATE public.users
                SET is_blocked = false, blocked_at = NULL, block_reason = NULL
                WHERE id = @userId AND is_blocked = true;";
            try { return await ExecuteAsync(sql, new { userId }, ct) > 0; }
            catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
        }
    }

    public async Task<bool> SetEmailConfirmedAsync(int userId, CancellationToken ct = default)
    {
        const string sql = @"
            UPDATE public.users
            SET is_email_confirmed = true, email_confirmation_token = NULL
            WHERE id = @userId AND is_email_confirmed = false;";
        try { return await ExecuteAsync(sql, new { userId }, ct) > 0; }
        catch (PostgresException ex) { throw SqlErrorTranslator.Translate(ex); }
    }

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

    private static (string Where, DynamicParameters Parameters) BuildWhere(UserFilter f)
    {
        var clauses = new List<string>();
        var p = new DynamicParameters();
        p.Add("PageSize", f.PageSize);
        p.Add("Offset", f.Offset);

        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            clauses.Add("(u.login ILIKE @Search OR u.email ILIKE @Search OR pa.first_name ILIKE @Search OR pa.last_name ILIKE @Search)");
            p.Add("Search", $"%{f.Search}%");
        }
        if (f.RoleId is int rid)
        {
            clauses.Add("EXISTS (SELECT 1 FROM public.user_role ur WHERE ur.user_id = u.id AND ur.role_id = @RoleId AND ur.is_active = true)");
            p.Add("RoleId", rid);
        }
        if (f.IsBlocked is bool ib)
        {
            clauses.Add("u.is_blocked = @IsBlocked");
            p.Add("IsBlocked", ib);
        }
        if (f.IsEmailConfirmed is bool iec)
        {
            clauses.Add("u.is_email_confirmed = @IsEmailConfirmed");
            p.Add("IsEmailConfirmed", iec);
        }

        return (clauses.Count > 0 ? "WHERE " + string.Join(" AND ", clauses) : string.Empty, p);
    }

    private sealed class UserRow : User
    {
        public int TotalCount { get; set; }
    }
}