using FluentMigrator.Runner;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace MountainClub.Infrastructure.Migrations;

public static class MigrationRunner
{
    public static string GetConnectionString()
    {
        var env = Environment.GetEnvironmentVariable("MOUNTAIN_CLUB_CONNECTION");
        if (!string.IsNullOrWhiteSpace(env))
            return env;

        var path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "MountainClub",
            "connection.json");

        if (!File.Exists(path))
            throw new FileNotFoundException($"Connection config not found: {path}");

        var configuration = new ConfigurationBuilder()
            .AddJsonFile(path, optional: false, reloadOnChange: false)
            .Build();

        return configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("Connection string 'Postgres' not found.");
    }

    public static void Run(bool rollback = false)
    {
        var connectionString = GetConnectionString();

        using var serviceProvider = new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddPostgres()
                .WithGlobalConnectionString(connectionString)
                .ScanIn(typeof(M001_LookupTables).Assembly).For.Migrations())
            .AddLogging(lb => lb.AddFluentMigratorConsole())
            .BuildServiceProvider();

        using var scope = serviceProvider.CreateScope();
        var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();

        if (rollback)
            runner.MigrateDown(0);
        else
            runner.MigrateUp();
    }
}