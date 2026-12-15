#nullable enable
using System;
using System.Data.Common;
using Infrastructure.Abstractions;
using Npgsql;
using StackExchange.Profiling;
using StackExchange.Profiling.Data;

namespace Infrastructure.Data;

public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;
    private readonly bool _enableProfiling;

    public DbConnectionFactory(string connectionString, bool enableProfiling)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
        _connectionString = connectionString;
        _enableProfiling = enableProfiling;
    }

    public DbConnection CreateConnection()
    {
        DbConnection connection = new NpgsqlConnection(_connectionString);

        if (!_enableProfiling)
            return connection;

        var profiler = MiniProfiler.Current;
        return profiler is null ? connection : new ProfiledDbConnection(connection, profiler);
    }
}