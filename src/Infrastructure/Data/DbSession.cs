using System.Data;
using Infrastructure.Abstractions;

namespace Infrastructure.Data;

public sealed class DbSession : IDbSession
{
    private readonly IDbConnectionFactory _factory;
    private IDbConnection? _connection;

    public DbSession(IDbConnectionFactory factory) => _factory = factory;

    public IDbConnection Connection
    {
        get
        {
            if (_connection is null)
            {
                _connection = _factory.CreateConnection();
                if (_connection.State != ConnectionState.Open)
                    _connection.Open();
            }
            return _connection;
        }
    }

    public IDbTransaction? CurrentTransaction { get; private set; }

    public void BeginTransaction()
    {
        if (CurrentTransaction is not null)
            throw new InvalidOperationException("Transaction is already open.");
        CurrentTransaction = Connection.BeginTransaction();
    }

    public void Commit()
    {
        CurrentTransaction?.Commit();
        CurrentTransaction?.Dispose();
        CurrentTransaction = null;
    }

    public void Rollback()
    {
        CurrentTransaction?.Rollback();
        CurrentTransaction?.Dispose();
        CurrentTransaction = null;
    }

    public void Dispose()
    {
        CurrentTransaction?.Dispose();
        _connection?.Dispose();
    }
}
