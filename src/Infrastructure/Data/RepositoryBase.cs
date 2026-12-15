#nullable enable
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Infrastructure.Abstractions;

namespace Infrastructure.Data;

public abstract class RepositoryBase
{
    protected IDbSession Session { get; }

    protected RepositoryBase(IDbSession session) =>
        Session = session ?? throw new System.ArgumentNullException(nameof(session));

    protected async Task<IReadOnlyList<T>> QueryListAsync<T>(
        string sql,
        object? parameters,
        CancellationToken ct)
    {
        var connection = await Session.GetOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            sql,
            parameters,
            transaction: Session.CurrentTransaction,
            cancellationToken: ct);

        var result = await connection.QueryAsync<T>(command);
        return result as IReadOnlyList<T> ?? result.ToList();
    }

    protected async Task<T?> QueryFirstAsync<T>(
        string sql,
        object? parameters,
        CancellationToken ct)
    {
        var connection = await Session.GetOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            sql,
            parameters,
            transaction: Session.CurrentTransaction,
            cancellationToken: ct);

        return await connection.QueryFirstOrDefaultAsync<T>(command);
    }

    protected async Task<int> ExecuteAsync(
        string sql,
        object? parameters,
        CancellationToken ct)
    {
        var connection = await Session.GetOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            sql,
            parameters,
            transaction: Session.CurrentTransaction,
            cancellationToken: ct);

        return await connection.ExecuteAsync(command);
    }

    protected async Task<T?> ScalarAsync<T>(
        string sql,
        object? parameters,
        CancellationToken ct)
    {
        var connection = await Session.GetOpenConnectionAsync(ct);
        var command = new CommandDefinition(
            sql,
            parameters,
            transaction: Session.CurrentTransaction,
            cancellationToken: ct);

        return await connection.ExecuteScalarAsync<T>(command);
    }
}