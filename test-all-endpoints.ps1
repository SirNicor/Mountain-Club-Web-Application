# ============================================================
# Генерация BCrypt хеша для "Password1"
# ============================================================

$bcryptDll = Get-ChildItem -Path "src\Infrastructure\bin\Debug\net10.0" -Filter "BCrypt.Net-Next.dll" -Recurse | Select-Object -First 1
if (-not $bcryptDll) {
    Write-Host "BCrypt.Net-Next.dll не найдена. Сначала выполните dotnet build" -ForegroundColor Red
    exit 1
}

Add-Type -Path $bcryptDll.FullName
$passwordHash = [BCrypt.Net.BCrypt]::HashPassword("Password1", 11)

Write-Host "Сгенерированный хеш для 'Password1':" -ForegroundColor Cyan
Write-Host $passwordHash -ForegroundColor Yellow

# ============================================================
# Создание миграции M022
# ============================================================

$migrationContent = @"
using FluentMigrator;

namespace Infrastructure.Migrations;

[Migration(202612150022)]
public class M022_CreateTestAdmin : Migration
{
    public override void Up()
    {
        Execute.Sql(@"
            -- Создаем тестового администратора с известным паролем
            INSERT INTO public.users (
                login, email, phone, password_hash, 
                is_email_confirmed, is_blocked, is_approved,
                created_at
            )
            VALUES (
                'test_admin', 'test_admin@mountainclub.local', '+79999999999',
                '$passwordHash',
                true, false, true,
                now()
            )
            ON CONFLICT (login) DO NOTHING;

            -- Назначаем роль Admin
            INSERT INTO public.user_role (user_id, role_id)
            SELECT u.id, r.id
            FROM public.users u
            CROSS JOIN public.role r
            WHERE u.login = 'test_admin' AND r.code = 'Admin'
            ON CONFLICT (user_id, role_id) DO NOTHING;

            -- Убеждаемся, что существующий admin_test одобрен
            UPDATE public.users
            SET is_approved = true, approved_at = now()
            WHERE login = 'admin_test' AND is_approved = false;
        ");
    }

    public override void Down()
    {
        Execute.Sql(@"
            DELETE FROM public.user_role
            WHERE user_id = (SELECT id FROM public.users WHERE login = 'test_admin');

            DELETE FROM public.users WHERE login = 'test_admin';
        ");
    }
}
"@

$migrationPath = "src\Infrastructure\Migrations\M022_CreateTestAdmin.cs"
$migrationContent | Out-File -FilePath $migrationPath -Encoding UTF8

Write-Host "Миграция создана: $migrationPath" -ForegroundColor Green

# ============================================================
# Применение миграции
# ============================================================

Write-Host "`nПрименение миграций..." -ForegroundColor Cyan
dotnet run --project tools/MigrationCli -- up

# ============================================================
# Обновление тестового скрипта
# ============================================================

$testScript = @"
`$ErrorActionPreference = 'Stop'
`$baseUrl = 'http://localhost:5220'

function Invoke-Json {
    param(
        [string]`$method,
        [string]`$path,
        [object]`$body = `$null,
        [string]`$token = `$null,
        [int]`$expected = 200
    )

    `$headers = @{ 'Content-Type' = 'application/json' }
    if (`$token) {
        `$headers['Authorization'] = "Bearer `$token"
    }

    `$uri = "`$baseUrl`$path"

    try {
        if (`$body) {
            `$jsonBody = `$body | ConvertTo-Json -Depth 10
            `$response = Invoke-WebRequest -Method `$method -Uri `$uri -Headers `$headers -Body `$jsonBody -UseBasicParsing
        } else {
            `$response = Invoke-WebRequest -Method `$method -Uri `$uri -Headers `$headers -UseBasicParsing
        }

        `$status = [int]`$response.StatusCode

        if (`$status -eq `$expected) {
            Write-Host "[PASS] `$method `$path -> `$status" -ForegroundColor Green
            return `$response
        } else {
            Write-Host "[FAIL] `$method `$path -> `$status (expected `$expected)" -ForegroundColor Red
            if (`$response.Content) {
                Write-Host "  Response: `$(`$response.Content)" -ForegroundColor Yellow
            }
            return `$null
        }
    } catch {
        `$status = 0
        if (`$_.Exception.Response) {
            `$status = [int]`$_.Exception.Response.StatusCode
        }

        if (`$status -eq `$expected) {
            Write-Host "[PASS] `$method `$path -> `$status" -ForegroundColor Green
            return `$_.Exception.Response
        } else {
            Write-Host "[FAIL] `$method `$path -> `$status (expected `$expected)" -ForegroundColor Red
            if (`$_.Exception.Response) {
                `$reader = New-Object System.IO.StreamReader(`$_.Exception.Response.GetResponseStream())
                `$reader.BaseStream.Position = 0
                `$responseBody = `$reader.ReadToEnd()
                Write-Host "  Response: `$responseBody" -ForegroundColor Yellow
            } else {
                Write-Host "  Error: `$(`$_.Exception.Message)" -ForegroundColor Yellow
            }
            return `$null
        }
    }
}

Write-Host "`n=== 1. Health check ===" -ForegroundColor Cyan
Invoke-Json GET '/health' -expected 200 | Out-Null

Write-Host "`n=== 2. Login test_admin (создан миграцией M022) ===" -ForegroundColor Cyan
`$adminLogin = Invoke-Json POST '/api/auth/login' -body @{
    loginOrEmail = 'bootstrap_admin'
    password     = 'Password1!'
} -expected 200

if (-not `$adminLogin) {
    Write-Host "CRITICAL: Не удалось войти как test_admin" -ForegroundColor Red
    exit 1
}

`$adminToken = (`$adminLogin.Content | ConvertFrom-Json).accessToken

Write-Host "`n=== 3. Register new user ===" -ForegroundColor Cyan
`$suffix = [guid]::NewGuid().ToString('N').Substring(0, 6)
`$userBody = @{
    login = "user_`$suffix"
    email = "user_`$suffix@mountainclub.local"
    phone = "+79001234567"
    password = 'UserPass123!'
    firstName = 'Test'
    lastName = 'User'
    gender = 'Male'
    experienceMonths = 12
    emergencyContactName = 'Emergency Contact'
    emergencyContactPhone = '+79001234568'
    consentToPdProcessing = `$true
}

`$registerResponse = Invoke-Json POST '/api/auth/register' -body `$userBody -expected 201

if (-not `$registerResponse) {
    Write-Host "CRITICAL: Не удалось зарегистрировать пользователя" -ForegroundColor Red
    exit 1
}

`$userId = (`$registerResponse.Content | ConvertFrom-Json).id

Write-Host "`n=== 4. Approve user (admin) ===" -ForegroundColor Cyan
Invoke-Json PATCH "/api/admin/users/`$userId/approve" -token `$adminToken -expected 200 | Out-Null

Write-Host "`n=== 5. Login approved user ===" -ForegroundColor Cyan
`$userLogin = Invoke-Json POST '/api/auth/login' -body @{
    loginOrEmail = "user_`$suffix"
    password = 'UserPass123!'
} -expected 200

if (-not `$userLogin) {
    Write-Host "CRITICAL: Не удалось войти как одобренный пользователь" -ForegroundColor Red
    exit 1
}

`$userToken = (`$userLogin.Content | ConvertFrom-Json).accessToken

Write-Host "`n=== 6. Create event (admin) ===" -ForegroundColor Cyan
`$eventBody = @{
    title = "Test Event"
    description = "Test event description"
    program = "Test program"
    preparation = "Test preparation"
    cancellationPolicy = "Test cancellation policy"
    eventTypeId = 1
    difficultyLevelId = 1
    locationId = 1
    eventDate = (Get-Date).AddDays(30).ToString("yyyy-MM-ddTHH:mm:ss")
    endDate = (Get-Date).AddDays(31).ToString("yyyy-MM-ddTHH:mm:ss")
    registrationDeadline = (Get-Date).AddDays(25).ToString("yyyy-MM-ddTHH:mm:ss")
    maxParticipants = 20
    price = 100.00
}

`$eventResponse = Invoke-Json POST '/api/admin/events' -body `$eventBody -token `$adminToken -expected 201

if (-not `$eventResponse) {
    Write-Host "CRITICAL: Не удалось создать мероприятие" -ForegroundColor Red
    exit 1
}

`$eventId = (`$eventResponse.Content | ConvertFrom-Json).id

Write-Host "`n=== 7. Get event (public) ===" -ForegroundColor Cyan
Invoke-Json GET "/api/events/`$eventId" -expected 200 | Out-Null

Write-Host "`n=== 8. Register for event (user) ===" -ForegroundColor Cyan
`$registrationBody = @{
    eventId = `$eventId
    emergencyContactName = 'Emergency Contact'
    emergencyContactPhone = '+79001234568'
}

`$registrationResponse = Invoke-Json POST '/api/registrations' -body `$registrationBody -token `$userToken -expected 201

if (-not `$registrationResponse) {
    Write-Host "CRITICAL: Не удалось зарегистрироваться на мероприятие" -ForegroundColor Red
    exit 1
}

`$registrationId = (`$registrationResponse.Content | ConvertFrom-Json).id

Write-Host "`n=== 9. Approve registration (admin) ===" -ForegroundColor Cyan
Invoke-Json PATCH "/api/registrations/`$registrationId/approve" -token `$adminToken -expected 200 | Out-Null

Write-Host "`n=== 10. Get user registrations ===" -ForegroundColor Cyan
Invoke-Json GET '/api/my/registrations' -token `$userToken -expected 200 | Out-Null

Write-Host "`n=== 11. Get notifications ===" -ForegroundColor Cyan
Invoke-Json GET '/api/notifications' -token `$userToken -expected 200 | Out-Null

Write-Host "`n=== 12. Publish event (admin) ===" -ForegroundColor Cyan
Invoke-Json PATCH "/api/admin/events/`$eventId/publish" -token `$adminToken -expected 200 | Out-Null

Write-Host "`n=== 13. Cancel event (admin) ===" -ForegroundColor Cyan
Invoke-Json PATCH "/api/admin/events/`$eventId/cancel" -token `$adminToken -expected 200 | Out-Null

Write-Host "`n=== 14. Delete event (admin) ===" -ForegroundColor Cyan
Invoke-Json DELETE "/api/admin/events/`$eventId" -token `$adminToken -expected 200 | Out-Null

Write-Host "`n=== Все тесты пройдены ===" -ForegroundColor Green
"@

$testScript | Out-File -FilePath "test-all-endpoints.ps1" -Encoding UTF8

Write-Host "`nТестовый скрипт обновлен: test-all-endpoints.ps1" -ForegroundColor Green
Write-Host "`nЗапустите тесты:" -ForegroundColor Cyan
Write-Host "  .\test-all-endpoints.ps1" -ForegroundColor Yellow