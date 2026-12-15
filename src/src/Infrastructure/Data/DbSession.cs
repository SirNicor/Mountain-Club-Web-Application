#nullable enable
using System;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Infrastructure.Abstractions;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Data;

public sealed class DbSession : IDbSession
{
    private readonly IDbConnectionFactory _factory;
    private readonly ILogger<DbSession> _logger;
    private DbConnection? _connection;
    private DbTransaction? _currentTransaction;
    private bool _disposed;

    public DbSession(IDbConnectionFactory factory, ILogger<DbSession> logger)
    {
        _factory = factory ?? throw new ArgumentNullException(nameof(factory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public DbConnection? Connection => _connection;
    public DbTransaction? CurrentTransaction => _currentTransaction;
    public bool HasActiveTransaction => _currentTransaction is not null;

    public async Task<DbConnection> GetOpenConnectionAsync(CancellationToken ct = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(DbSession));

        if (_connection is null || _connection.State is ConnectionState.Closed or ConnectionState.Broken)
        {
            if (_connection is not null)
            {
                _logger.LogDebug("Disposing broken/closed connection");
                await _connection.DisposeAsync();
            }

            _connection = _factory.CreateConnection();

            _logger.LogDebug("Opening database connection asynchronously");
            await _connection.OpenAsync(ct);
            _logger.LogDebug("Database connection opened successfully");
        }

        return _connection;
    }

    public async Task BeginTransactionAsync(CancellationToken ct = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(DbSession));

        if (_currentTransaction is not null)
            throw new InvalidOperationException("Transaction is already open. Nested transactions are not supported; reuse the active one.");

        var connection = await GetOpenConnectionAsync(ct);

        _logger.LogDebug("Beginning transaction");
        _currentTransaction = await connection.BeginTransactionAsync(ct);
        _logger.LogDebug("Transaction started");
    }

    public async Task CommitAsync(CancellationToken ct = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(DbSession));

        if (_currentTransaction is null)
            return;

        _logger.LogDebug("Committing transaction");
        try
        {
            await _currentTransaction.CommitAsync(ct);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
        _logger.LogDebug("Transaction committed");
    }

    public async Task RollbackAsync(CancellationToken ct = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(DbSession));

        if (_currentTransaction is null)
            return;

        _logger.LogDebug("Rolling back transaction");
        try
        {
            await _currentTransaction.RollbackAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during transaction rollback");
            throw;
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
        _logger.LogDebug("Transaction rolled back");
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;

        if (_currentTransaction is not null)
        {
            _logger.LogWarning("Disposing DbSession with active transaction - performing emergency rollback");
            try
            {
                await _currentTransaction.RollbackAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rolling back transaction during dispose");
            }

            try
            {
                await _currentTransaction.DisposeAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disposing transaction during dispose");
            }

            _currentTransaction = null;
        }

        if (_connection is not null)
        {
            _logger.LogDebug("Closing and disposing database connection");
            await _connection.DisposeAsync();
            _connection = null;
        }
    }
}