using System;
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Infrastructure.Abstractions;

namespace Infrastructure.Data;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly IDbSession _session;

    public UnitOfWork(IDbSession session) => _session = session;

    public async Task<TResult> ExecuteAsync<TResult>(
        Func<CancellationToken, Task<TResult>> action,
        CancellationToken ct = default)
    {
        _session.BeginTransaction();
        try
        {
            var result = await action(ct);
            _session.Commit();
            return result;
        }
        catch
        {
            _session.Rollback();
            throw;
        }
    }

    public async Task ExecuteAsync(
        Func<CancellationToken, Task> action,
        CancellationToken ct = default)
    {
        _session.BeginTransaction();
        try
        {
            await action(ct);
            _session.Commit();
        }
        catch
        {
            _session.Rollback();
            throw;
        }
    }
}
