#nullable enable
using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Infrastructure.Abstractions;

namespace Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IDbSession _session;

    public UnitOfWork(IDbSession session) =>
        _session = session ?? throw new ArgumentNullException(nameof(session));

    public async Task<TResult> ExecuteAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken ct = default)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));

        var ownsTransaction = !_session.HasActiveTransaction;

        if (ownsTransaction)
        {
            await _session.BeginTransactionAsync(ct);
        }

        try
        {
            var result = await action(ct);

            if (ownsTransaction)
            {
                await _session.CommitAsync(ct);
            }

            return result;
        }
        catch
        {
            if (ownsTransaction)
            {
                try
                {
                    await _session.RollbackAsync(ct);
                }
                catch
                {
                    // Swallow rollback exceptions, preserve original exception
                }
            }
            throw;
        }
    }

    public async Task ExecuteAsync(
        Func<CancellationToken, Task> action,
        CancellationToken ct = default)
    {
        if (action is null) throw new ArgumentNullException(nameof(action));

        var ownsTransaction = !_session.HasActiveTransaction;

        if (ownsTransaction)
        {
            await _session.BeginTransactionAsync(ct);
        }

        try
        {
            await action(ct);

            if (ownsTransaction)
            {
                await _session.CommitAsync(ct);
            }
        }
        catch
        {
            if (ownsTransaction)
            {
                try
                {
                    await _session.RollbackAsync(ct);
                }
                catch
                {
                    // Swallow rollback exceptions, preserve original exception
                }
            }
            throw;
        }
    }
}