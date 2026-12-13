using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Domain.Abstractions.Repositories.Identity;
using Domain.Entities.Identity;
using Infrastructure.Abstractions;
using Infrastructure.Data;

namespace Infrastructure.Repositories;

public sealed class UserRepository : RepositoryBase, IUserRepository
{
    public UserRepository(IDbSession session) : base(session) { }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE id = @id;";
        return await Session.Connection.QueryFirstOrDefaultAsync<User>(
            new CommandDefinition(sql, new { id }, cancellationToken: ct));
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE email = @email;";
        return await Session.Connection.QueryFirstOrDefaultAsync<User>(
            new CommandDefinition(sql, new { email }, cancellationToken: ct));
    }

    public async Task<User?> GetByLoginAsync(string login, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE login = @login;";
        return await Session.Connection.QueryFirstOrDefaultAsync<User>(
            new CommandDefinition(sql, new { login }, cancellationToken: ct));
    }

        public async Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE phone = @phone;";
        return await Session.Connection.QueryFirstOrDefaultAsync<User>(
            new CommandDefinition(sql, new { phone }, cancellationToken: ct));
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.users WHERE email = @email);";
        return await Session.Connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { email }, cancellationToken: ct));
    }

    public async Task<bool> ExistsByLoginAsync(string login, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.users WHERE login = @login);";
        return await Session.Connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { login }, cancellationToken: ct));
    }

    public async Task<bool> ExistsByPhoneAsync(string phone, CancellationToken ct = default)
    {
        const string sql = "SELECT EXISTS(SELECT 1 FROM public.users WHERE phone = @phone);";
        return await Session.Connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(sql, new { phone }, cancellationToken: ct));
    }

    public Task<Domain.Common.PagedResult<User>> GetPagedAsync(Domain.Abstractions.Repositories.Identity.UserFilter filter, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public async Task<int> CreateAsync(User user, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO public.users (login, email, phone, password_hash, is_email_confirmed, is_blocked, created_at)
            VALUES (@Login, @Email, @Phone, @PasswordHash, @IsEmailConfirmed, @IsBlocked, @CreatedAt)
            RETURNING id;";
        return await Session.Connection.ExecuteScalarAsync<int>(
            new CommandDefinition(sql, user, cancellationToken: ct));
    }

    public Task<bool> UpdateAsync(User user, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<bool> SetBlockedAsync(int userId, bool isBlocked, string? reason, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public Task<bool> SetEmailConfirmedAsync(int userId, CancellationToken ct = default) =>
        throw new System.NotImplementedException();

    public async Task<bool> UpdateLastLoginAsync(int userId, CancellationToken ct = default)
    {
        const string sql = "UPDATE public.users SET last_login_at = NOW() WHERE id = @userId;";
        var affected = await Session.Connection.ExecuteAsync(
            new CommandDefinition(sql, new { userId }, cancellationToken: ct));
        return affected > 0;
    }
}
