#nullable enable
using System;
using System.Data.Common;
using Infrastructure.Abstractions;
using Npgsql;

namespace Infrastructure.Data;

public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Connection string cannot be null or empty.", nameof(connectionString));
        _connectionString = connectionString;
    }

    public DbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}