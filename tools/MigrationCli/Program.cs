using Infrastructure.Migrations;

namespace MigrationCli;

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            return Execute(args);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Migration command failed: {ex.Message}");
            return 1;
        }
    }

    private static int Execute(string[] args)
    {
        var command = args.Length == 0 ? "up" : args[0].ToLowerInvariant();

        switch (command)
        {
            case "up":
                MigrationRunner.MigrateUp();
                return 0;

            case "down":
                return ExecuteDown(args.Skip(1).ToArray());

            case "list":
                MigrationRunner.ListMigrations(Console.Out);
                return 0;

            case "help" or "--help" or "-h":
                PrintUsage();
                return 0;

            default:
                Console.Error.WriteLine($"Unknown command: '{args[0]}'.");
                PrintUsage();
                return 1;
        }
    }

    private static int ExecuteDown(string[] options)
    {
        long? targetVersion = null;
        var force = false;

        for (var i = 0; i < options.Length; i++)
        {
            switch (options[i])
            {
                case "--to" when i + 1 < options.Length && long.TryParse(options[i + 1], out var parsed):
                    targetVersion = parsed;
                    i++;
                    break;

                case "--force":
                    force = true;
                    break;

                default:
                    Console.Error.WriteLine($"Invalid argument for 'down': '{options[i]}'.");
                    PrintUsage();
                    return 1;
            }
        }

        if (targetVersion is null || targetVersion < 0)
        {
            Console.Error.WriteLine("'down' requires '--to <version>' with a non-negative migration version.");
            PrintUsage();
            return 1;
        }

        if (targetVersion == 0)
        {
            var environment = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production";
            if (!force || !string.Equals(environment, "Development", StringComparison.OrdinalIgnoreCase))
            {
                Console.Error.WriteLine(
                    "Rollback to 0 is allowed only with an explicit '--force' flag and DOTNET_ENVIRONMENT=Development " +
                    $"(current environment: '{environment}', force: {force}).");
                return 1;
            }
        }

        MigrationRunner.MigrateDown(targetVersion.Value);
        return 0;
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage: MigrationCli [up | down --to <version> [--force] | list]");
        Console.WriteLine("  up                    Apply all pending migrations (default when no arguments).");
        Console.WriteLine("  down --to <version>   Roll back to the given migration version.");
        Console.WriteLine("                        Version 0 additionally requires --force and DOTNET_ENVIRONMENT=Development.");
        Console.WriteLine("  list                  Show all migrations and whether they are applied.");
        Console.WriteLine("Connection: MOUNTAIN_CLUB_CONNECTION or %APPDATA%/MountainClub/connection.json (ConnectionStrings:Postgres).");
    }
}
