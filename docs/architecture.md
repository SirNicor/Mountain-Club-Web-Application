# Архитектура

## Слои и зависимости (§4.3)
- **Domain** — не зависит ни от чего. Сущности (`BaseEntity`/`LookupEntity`/`OrderedLookupEntity`),
  интерфейсы репозиториев, исключения, константы RBAC, `PagedRequest`/`PagedResult`/`SortDirection`.
- **Application** — зависит только от Domain. Порты (`Application.Abstractions.Ports`), сервисы,
  контракты, мапперы, валидаторы. Не знает про Infrastructure/Dapper/Npgsql.
- **Infrastructure** — зависит от Domain+Application. Dapper-репозитории (`RepositoryBase`),
  `DbSession`/`UnitOfWork`, `SqlErrorTranslator`, миграции, DI, storage/security.
- **Api** — зависит от всех. Minimal API, middleware, JWT, статика.

## Порты (Application.Abstractions.Ports)
`IFileStorage`, `IFileValidator`, `IImageProcessor`, `IUploadLimits`, `IAccessTokenProvider`,
`IPasswordHasher`, `IClock`, `ICurrentUserAccessor`, `ISlugGenerator`, `IPermissionChecker`,
`IRefreshTokenGenerator`, `IUnitOfWork`, `ISortFieldValidator<T>`.

## Инварианты
- §4.9: optional-параметры до `CancellationToken` запрещены; `ct` всегда последний.
- Guarded UPDATE для счётчиков (`available`, `current_participants`, `issued`, `returned`,
  `required`, `photos_count`): относительный `SET col = col ± δ WHERE <инвариант>` + проверка строк.
  Гонка разрешается БД, не кодом.
- Пересчёт агрегатов запросом (`photos_count = (SELECT COUNT(*) ...)`), не инкрементом в памяти.
- Мутации в транзакции `IUnitOfWork.ExecuteAsync`; побочные эффекты (удаление файлов) — после коммита;
  compensate-delete при сбое загрузки.
- Валидация файлов по сигнатуре (magic bytes), не по Content-Type.
- Уникальность через `[Unique]` + перехват 23505 → 409 (без предварительного SELECT).
- ORDER BY только через `ISortFieldValidator<T>` (белый список колонок).
- Гость видит только `is_published AND is_public`.

## Маппинг исключений → ProblemDetails (ExceptionHandlingMiddleware)
| Исключение | HTTP |
|---|---|
| NotFoundException | 404 |
| BusinessException | 422 |
| ConcurrencyException / DuplicateException | 409 |
| PermissionDeniedException | 403 |
| ValidationException (ValidationFilter) | 400 |

## Сортировка
Закрытые generics `ISortFieldValidator<T>` зарегистрированы для
Event/Registration/Equipment/Article/Audit/User/Album.