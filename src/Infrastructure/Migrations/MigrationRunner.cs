using FluentMigrator.Runner;
using FluentMigrator.Runner.Initialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Migrations;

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

    public static void MigrateUp() =>
        WithRunner((runner, _) => runner.MigrateUp());

    public static void MigrateDown(long targetVersion) =>
        WithRunner((runner, _) => runner.MigrateDown(targetVersion));

    public static void ListMigrations(TextWriter output) =>
        WithRunner((_, provider) =>
        {
            var loader = provider.GetRequiredService<IMigrationInformationLoader>();
            var versionLoader = provider.GetRequiredService<IVersionLoader>();
            var applied = new HashSet<long>(versionLoader.VersionInfo.AppliedMigrations());

            foreach (var migration in loader.LoadMigrations())
            {
                var info = migration.Value;
                var status = applied.Contains(info.Version) ? "applied" : "pending";
                output.WriteLine($"{info.Version}  {status,-8}  {info.Description}");
            }
        });

    private static void WithRunner(Action<IMigrationRunner, IServiceProvider> action)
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
        action(scope.ServiceProvider.GetRequiredService<IMigrationRunner>(), scope.ServiceProvider);
    }
}
