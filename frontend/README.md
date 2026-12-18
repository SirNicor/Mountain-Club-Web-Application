# Frontend (Vue 3 + TS + Vite + Pinia + Tailwind)

Сборка: npm run build, файлы попадают в ../src/Api/wwwroot/.

Режимы работы

Dev (с HMR):
    npm run dev            # http://localhost:5173
Vite-прокси перенаправляет /api и /health на https://localhost:7063.
Backend должен быть запущен на https-профиле.

Prod (через backend wwwroot):
    npm run build          # собирает в ../src/Api/wwwroot
    # затем из корня backend:
    dotnet run --project src/Api --launch-profile https

Токены и сессия
- accessToken + user — Pinia (память), в localStorage не пишутся.
- refreshToken — HttpOnly cookie mountain_club_refresh (Secure, SameSite=None, Path=/api/auth);
  backend выполняет ротацию с reuse detection.
- При старте приложения выполняется тихий POST /api/auth/refresh (bootstrap): сессия
  восстанавливается после перезагрузки страницы; без cookie пользователь остаётся гостем.
  Роутер устанавливается после bootstrap, чтобы guards видели восстановленную сессию.
- Роли декодируются из JWT-claim'ов (ClaimTypes.Role, длинный URI).
- Ограничение ротации: одновременная загрузка двух вкладок может попасть в reuse detection
  и отозвать все сессии (single-flight защищает только параллельные запросы одной вкладки).

401 и VITE_DISABLE_SILENT_REFRESH
- false (default): одна попытка refresh (single-flight — параллельные 401 ждут один запрос);
  при успехе — повтор исходного запроса один раз; при неудаче — logout + тост.
- true: 401 сразу приводит к logout + тост «Сессия истекла, войдите снова» (аварийный режим);
  bootstrap при старте также отключается.
- Ошибки форм входа/регистрации (422/400/409) обрабатываются самими формами и не трогают сессию.

Тестовые учётные записи (вводятся вручную в форме /login, в код не пишутся):
- admin_test / Password1!
- instructor_test / Password1!