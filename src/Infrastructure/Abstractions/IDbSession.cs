#nullable enable
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace Infrastructure.Abstractions;

public interface IDbSession : IAsyncDisposable
{
    DbConnection? Connection { get; }
    DbTransaction? CurrentTransaction { get; }
    bool HasActiveTransaction { get; }

    Task<DbConnection> GetOpenConnectionAsync(CancellationToken ct = default);
    Task BeginTransactionAsync(CancellationToken ct = default);
    Task CommitAsync(CancellationToken ct = default);
    Task RollbackAsync(CancellationToken ct = default);
}