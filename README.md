# Mountain Club — Web Application

Бэкенд веб-приложения горного клуба: мероприятия, заявки на участие, снаряжение,
фотоальбомы, статьи, справочники, пользователи/роли (RBAC), аудит и уведомления.

## Стек
- .NET 10, ASP.NET Core Minimal API
- Clean Architecture: `Domain` / `Application` / `Infrastructure` / `Api`
- Dapper + Npgsql (PostgreSQL), FluentMigrator (миграции)
- JWT (access) + refresh-token cookie (ротация, reuse detection)
- FluentValidation, MiniProfiler, SixLabors.ImageSharp, BCrypt.Net-Next
- xUnit + Moq (юнит-тесты), Bruno (API-коллекция)

## Структура
```
src/Domain          сущности, интерфейсы репозиториев, исключения, RBAC-константы
src/Application     сервисы, порты, контракты, мапперы, валидаторы
src/Infrastructure  Dapper-репозитории, миграции, DI, storage/security
src/Api             endpoints, middleware, JWT, статика
tools/MigrationCli  up / down / list
tests/Unit          юнит-тесты
bruno/              API-коллекция
docs/               архитектура, RBAC, endpoints, tz-delta
```

## Запуск
1. PostgreSQL. Строка подключения (`ConnectionStrings:Postgres`) задаётся одним из способов:
   - `src/Api/appsettings.Development.json` / env для Api;
   - для MigrationCli: env `MOUNTAIN_CLUB_CONNECTION` или `%APPDATA%/MountainClub/connection.json`.
2. Миграции:
   ```
   dotnet run --project tools/MigrationCli -- up
   dotnet run --project tools/MigrationCli -- list   # статус
   ```
3. API (порт 5220):
   ```
   dotnet run --project src/Api
   ```
4. Фронтенд (отдельный репозиторий) на `http://localhost:5173` (CORS `Cors:AllowedOrigin`).

## Тестовые учётные записи (сид M011/M012)
| Логин | Пароль | Роль |
|---|---|---|
| admin_test | Password1! | Admin |
| instructor_test | Password1! | Instructor |

## Тесты
```
dotnet test tests/Unit/Unit.csproj
```

## API-коллекция
Открой `bruno/` в Bruno, окружение `local`, выполни `auth/login-admin` и
`auth/login-instructor` (токены сохраняются в env), затем остальные запросы.

## Документация
- [docs/architecture.md](docs/architecture.md) — слои, порты, инварианты
- [docs/rbac.md](docs/rbac.md) — матрица RBAC (роли × страницы × активности)
- [docs/endpoints.md](docs/endpoints.md) — каталог эндпоинтов
- [docs/tz-delta.md](docs/tz-delta.md) — отклонения от ТЗ и долги