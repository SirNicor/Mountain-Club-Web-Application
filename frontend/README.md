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

Токены
- accessToken + user - Pinia (память); после перезагрузки вход повторно.
- refreshToken - HttpOnly cookie mountain_club_refresh (Secure, SameSite=None, Path=/api/auth).
- Роли декодируются из JWT-claim'ов (ClaimTypes.Role).

401 и VITE_DISABLE_SILENT_REFRESH
- true (default): 401 приводит к logout + тост.
- false: одна попытка POST /api/auth/refresh; при успехе - повтор запроса.

Тестовые учётные записи (вводятся вручную в форме /login, в код не пишутся):
- admin_test / Password1!
- instructor_test / Password1!