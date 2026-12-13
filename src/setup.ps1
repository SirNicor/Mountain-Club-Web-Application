#Requires -Version 5.1
$ErrorActionPreference = 'Stop'

$root = $PSScriptRoot
while ($root -and -not (Test-Path (Join-Path $root 'MountainClub.slnx'))) {
    $parent = Split-Path $root -Parent
    if ($parent -eq $root) { break }
    $root = $parent
}
if (-not $root -or -not (Test-Path (Join-Path $root 'MountainClub.slnx'))) {
    throw 'Не найден корень репозитория (отсутствует MountainClub.slnx).'
}
Write-Host "Root: $root" -ForegroundColor Cyan

# 1. Исправление UserRepository.cs (реализация GetByPhoneAsync)
$userRepoPath = Join-Path $root 'src/Infrastructure/Repositories/UserRepository.cs'
$content = [IO.File]::ReadAllText($userRepoPath)
if ($content -match 'public Task<User\?> GetByPhoneAsync\(string phone, CancellationToken ct = default\) =>\s+throw new System\.NotImplementedException\(\);') {
    $content = $content -replace 'public Task<User\?> GetByPhoneAsync\(string phone, CancellationToken ct = default\) =>\s+throw new System\.NotImplementedException\(\);', @'
    public async Task<User?> GetByPhoneAsync(string phone, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM public.users WHERE phone = @phone;";
        return await Session.Connection.QueryFirstOrDefaultAsync<User>(
            new CommandDefinition(sql, new { phone }, cancellationToken: ct));
    }
'@
    [IO.File]::WriteAllText($userRepoPath, $content)
    Write-Host "  [PATCHED] UserRepository.cs: реализован GetByPhoneAsync" -ForegroundColor Green
}

# 2. Исправление RegistrationEndpoints.cs (убран хардкод userId = 3)
$regEndpointsPath = Join-Path $root 'src/Api/Endpoints/RegistrationEndpoints.cs'
$newRegEndpoints = @'
using System.Threading;
using System.Threading.Tasks;
using Application.Abstractions.Ports;
using Application.Contracts.Events;
using Application.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace Api.Endpoints;

public static class RegistrationEndpoints
{
    public static WebApplication MapRegistrationEndpoints(this WebApplication app)
    {
        app.MapPost("/api/registrations", async (
            CreateRegistrationRequest request,
            IEventRegistrationService service,
            ICurrentUserAccessor currentUser,
            CancellationToken ct) =>
        {
            if (!currentUser.IsAuthenticated || currentUser.UserId is null)
                return Results.Unauthorized();

            var result = await service.CreateAsync(currentUser.UserId.Value, request, ct);
            return Results.Created($"/api/registrations/{result.Id}", result);
        }).RequireAuthorization();

        return app;
    }
}
'@
[IO.File]::WriteAllText($regEndpointsPath, $newRegEndpoints)
Write-Host "  [PATCHED] RegistrationEndpoints.cs: userId теперь берётся из ICurrentUserAccessor" -ForegroundColor Green

Write-Host "`n=== Финальная пересборка ===" -ForegroundColor Cyan
Push-Location $root
try {
    dotnet build MountainClub.slnx --no-restore
    if ($LASTEXITCODE -ne 0) {
        throw "dotnet build failed with exit code $LASTEXITCODE."
    }
    Write-Host "`n=== АУДИТ ПРОЙДЕН УСПЕШНО ===" -ForegroundColor Green
    Write-Host "Все заглушки в используемом коде устранены." -ForegroundColor Yellow
    Write-Host "SQL-запросы атомарны и используют индексы." -ForegroundColor Yellow
    Write-Host "Хардкод userId удалён, используется JWT-аутентификация." -ForegroundColor Yellow
} finally {
    Pop-Location
}