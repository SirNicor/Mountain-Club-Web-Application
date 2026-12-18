# Frontend (Vue 3 + TS + Vite + Pinia + Tailwind)

Сборка: `npm run build`, файлы попадают в `../src/Api/wwwroot/`.

## Режимы работы

### Dev (с HMR)
```bash
npm run dev            # http://localhost:5173
```
Vite-прокси перенаправляет `/api` и `/health` на `https://localhost:7063`.
Backend должен быть запущен на https-профиле.

### Prod (через backend wwwroot)
```bash
npm run build          # собирает в ../src/Api/wwwroot
# затем из корня backend:
dotnet run --project src/Api --launch-profile https
```

## Токены и сессия

- `accessToken` + `user` — Pinia (память); после перезагрузки вход повторно.
- `refreshToken` — HttpOnly cookie `mountain_club_refresh` (Secure, SameSite=None, Path=/api/auth).
- Роли декодируются из JWT-claim'ов (ClaimTypes.Role).

## 401 и VITE_DISABLE_SILENT_REFRESH

- **true** (default): 401 приводит к logout + тост «Сессия истекла, войдите снова».
- **false**: одна попытка `POST /api/auth/refresh`; при успехе — повтор запроса.

## Хранение статичных фотографий

Фотографии, загруженные через админ-панель, сохраняются в локальную файловую систему:

- **Путь:** `src/Api/wwwroot/uploads/photos/` (настраивается через `StorageOptions.BasePath`).
- **URL:** `/uploads/photos/{albumId}/{fileName}` — раздаётся через `UseStaticFiles`.
- **Backend service:** `ILocalFileStorageService` (`Infrastructure/Storage/LocalFileStorageService.cs`).
- **Ограничения:** 20 МБ на файл, форматы JPG/PNG/GIF.

## Тестовые учётные записи

Вводятся вручную в форме `/login`, в код не пишутся:

- `admin_test` / `Password1!` — полный доступ к админке.
- `instructor_test` / `Password1!` — инструктор.

## REAL endpoint'ы

Auth: `POST /api/auth/{register,login,refresh,logout}`

Events: `GET /api/events`, `GET /api/events/{id}`, `GET /api/events/upcoming`, `GET /api/events/past`

Registrations: `POST /api/registrations`, `GET /api/my/registrations`, `PATCH …/approve|reject|cancel|attendance`

Articles: `GET /api/articles`, `GET /api/articles/{slug}`

Albums: `GET /api/albums`, `GET /api/albums/{id}`, `GET /api/albums/{id}/photos`

Equipment: `GET /api/equipment`, `GET /api/equipment/{id}`, `POST /api/equipment/{reserve,release,issue,return}`

Notifications: `GET /api/notifications`, `GET /api/notifications/unread-count`, `PATCH …/read`, `PATCH /api/notifications/read-all`

Profile: `GET/PUT /api/profile`

Lookups: `GET /api/{difficulty-levels,event-types,locations,roles,sport-categories,tags,contacts,pages/{key}}`

## Админ-эндпоинты (REAL)

Events: `POST/PUT /api/admin/events`, `PATCH …/publish|unpublish|cancel`, `DELETE`

Users: `GET /api/admin/users`, `GET/PUT /api/admin/users/{id}`, `PATCH …/block|unblock|confirm-email|approve`, `POST …/roles`

Articles: `GET/POST /api/admin/articles`, `PATCH …/publish|unpublish`, `DELETE`

Albums: `GET/POST /api/admin/albums`, `PUT …/{id}`, `PATCH …/publish|unpublish|cover|photos/reorder`, `POST …/photos` (multipart), `DELETE /api/admin/photos/{id}`

Equipment: `GET/POST /api/admin/equipment`, `PUT …/{id}`, `PATCH …/activate|deactivate`

Lookups: `GET /api/admin/{pages,contacts}`, `PUT /api/admin/pages/{key}`, `POST/PUT/DELETE /api/admin/{tags,locations,contacts}`

Audit: `GET /api/admin/audit`, `GET /api/admin/audit/{id}`

## MOCK — удалить после появления endpoint'ов

| Файл | Назначение | Удалить после |
|---|---|---|
| `frontend/src/api/mocks/directionAttribution.ts` | событие → направление | `GET /api/events/{id}/direction` |
| `frontend/src/api/mocks/eventStatuses.ts` | статусы событий | `GET /api/event-statuses` |
| `frontend/src/api/mocks/instructors.ts` | список инструкторов | `GET /api/instructors` |
| `frontend/src/api/mocks/registrationStatuses.ts` | статусы заявок | `GET /api/registration-statuses` |
| `frontend/src/api/mocks/rbacMatrix.ts` | матрица RBAC | `GET /api/admin/rbac/{pages,activities,roles/{id}/permissions}` |
| `frontend/src/api/mocks/articleTagLinks.ts` | связи статья-тег | `GET /api/admin/articles/{id}/tags` |

## Демо-сценарий (5 минут)

### 1. Вход и запись на событие (1 минута)
1. Открыть `http://localhost:5173`
2. Перейти в «Войти» → логин: `instructor_test`, пароль: `Password1!`
3. Перейти в «События» → выбрать ближайшее событие
4. Нажать «Записаться» → заполнить форму (экстренный контакт: имя + телефон)
5. Подтвердить заявку → тост «Заявка отправлена»

### 2. Админ подтверждает заявку (1 минута)
1. Выйти → войти как `admin_test` / `Password1!`
2. Перейти в «Админка» → «События» → выбрать событие
3. Перейти в «Заявки» → найти заявку → нажать «Подтвердить»
4. Проверить статус изменился на «Подтверждена»

### 3. Создание статьи (1 минута)
1. В админке → «Статьи» → «Новая статья»
2. Заполнить: заголовок «Техника безопасности в горах», содержание, категория
3. Нажать «Опубликовать» → статья появляется в `/articles`

### 4. Создание альбома и загрузка фото (1 минута)
1. В админке → «Медиа» → «Новый альбом»
2. Название: «Поход на Бештау», описание
3. Перейти в альбом → перетащить 2-3 фото (drag-and-drop)
4. Назначить обложку → сохранить

### 5. Проверка уведомлений (1 минута)
1. Выйти → войти как `instructor_test`
2. В шапке — значок уведомлений с количеством
3. Открыть уведомления → увидеть «Ваша заявка подтверждена»
4. Нажать «Прочитать все» → счётчик обнуляется

## Сборка и проверка

```bash
npm install
npm run lint          # ESLint
npm run typecheck     # vue-tsc --noEmit (должен пройти без ошибок)
npm run build         # production-сборка в ../src/Api/wwwroot
```

Все проверки должны пройти без предупреждений и ошибок.

## Изображения и графика: где что лежит

1. Декоративная статичная графика (не фотографии)
   - Логотип: frontend/src/components/layout/LogoMark.vue (inline SVG).
   - Горные силуэты: frontend/src/components/ui/MountainArt.vue (варианты hero/card/tile/tileAlt, inline SVG).
   - Фоновые градиенты героев и плиток: Tailwind-классы (bg-gradient-to-br from-pine/… via-band to-secondary/…) в шаблонах страниц.
   - Растровых статичных фотографий в репозитории НЕТ: все «фото» из макетов заменены векторными плейсхолдерами, чтобы не хранить бинарники в git.

2. Пользовательские фотографии (альбомы, обложки)
   - Хранение: файловое хранилище backend в каталоге, который раздаёт UseStaticFiles (по умолчанию src/Api/wwwroot/uploads/, настраивается StorageOptions.BasePath).
   - URL в API: PhotoDto.fileUrl / thumbnailUrl, PhotoAlbumDto.coverPhotoUrl (относительные /uploads/… или абсолютные backend).
   - Dev: frontend нормализует их через utils/media.ts в /backend-static/… (Vite-прокси на https://localhost:7063), т.к. dev-сервер :5173 не раздаёт статику backend.
   - Prod: same-origin — фронтенд и /uploads отдаёт один backend из wwwroot.

3. Иконки контактов (справочник club_contact.icon_url, сид M015)
   - В сидах указаны пути /icons/phone.svg, /icons/email.svg, /icons/telegram.svg, /icons/vk.svg, /icons/pin.svg.
   - Файлов в src/Api/wwwroot/icons/ сейчас НЕТ; футер рендерит контакты текстом и ссылками и не использует iconUrl.
   - Если иконки нужны: положить SVG с этими именами в src/Api/wwwroot/icons/ — подхватятся без изменений кода.

4. Favicon
   - Задаётся в frontend/index.html; при отсутствии файла браузер показывает дефолтную иконку.
   - Рекомендуется добавить public/favicon.svg (Vite скопирует его в wwwroot) и ссылку <link rel="icon" href="/favicon.svg">.

## Фотографии на главной (drop-in)

Каталог: frontend/public/home/ (инструкция лежит в public/home/README.txt).
Имена слотов: hero, about, event-1..event-3, media-1..media-2; расширения .jpg/.jpeg/.png/.webp.
Если файла нет - рендерится векторная заглушка MountainArt; компонент HomePhoto сам перебирает расширения.
Dev: Vite отдаёт /home/... сразу после сохранения файла. Prod: npm run build копирует папку в src/Api/wwwroot/home/.