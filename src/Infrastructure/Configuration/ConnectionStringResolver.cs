#nullable enable
using System;
using System.IO;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Configuration;

public static class ConnectionStringResolver
{
    public const string EnvironmentVariableName = "MOUNTAIN_CLUB_CONNECTION";
    public const string ConnectionStringKey = "Postgres";

    public static string? TryResolve(IConfiguration? configuration = null)
    {
        var fromEnv = Environment.GetEnvironmentVariable(EnvironmentVariableName);
        if (!string.IsNullOrWhiteSpace(fromEnv))
            return fromEnv;

        var appDataPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MountainClub",
            "connection.json");

        if (File.Exists(appDataPath))
        {
            var local = new ConfigurationBuilder()
                .AddJsonFile(appDataPath, optional: true, reloadOnChange: false)
                .Build();
            var fromLocal = local.GetConnectionString(ConnectionStringKey);
            if (!string.IsNullOrWhiteSpace(fromLocal))
                return fromLocal;
        }

        var fromConfiguration = configuration?.GetConnectionString(ConnectionStringKey);
        return string.IsNullOrWhiteSpace(fromConfiguration) ? null : fromConfiguration;
    }

    public static string Resolve(IConfiguration? configuration = null) =>
        TryResolve(configuration) ?? throw new InvalidOperationException(
            "Postgres connection string is not configured. Checked sources in order: " +
            $"environment variable '{EnvironmentVariableName}', " +
            @"'%APPDATA%\MountainClub\connection.json', " +
            "user-secrets (Development), appsettings.json key 'ConnectionStrings:Postgres'.");
}