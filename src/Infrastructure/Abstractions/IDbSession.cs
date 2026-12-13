using System;
using System.Data;

namespace Infrastructure.Abstractions;

public interface IDbSession : IDisposable
{
    IDbConnection Connection { get; }
    IDbTransaction? CurrentTransaction { get; }
    void BeginTransaction();
    void Commit();
    void Rollback();
}
