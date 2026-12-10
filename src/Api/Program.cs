using Dapper;
using MountainClub.Infrastructure.Migrations;

var builder = WebApplication.CreateBuilder(args);

Dapper.DefaultTypeMap.MatchNamesWithUnderscores = true;

builder.Services.AddSingleton(MigrationRunner.GetConnectionString());

MigrationRunner.Run(args.Contains("--db-rollback"));

var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();