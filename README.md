# БарсГрупп — лабораторные работы по разработке информационных систем

Студент: Чудновская Яна Владимировна  
Группа: ТРИС-3-23  
Курс: 4

## Тема проекта

Учет состояния сети с прогнозированием потенциальных проблем 
(подсистема «Управление техническим обслуживанием» АО «Казахтелеком»)
Подходящая тема из списка №14. Повреждение кабеля

## Стек

- Vue 3
- ASP.NET Core
- PostgreSQL

## Лабораторные работы и материалы

| № | Тема | Материалы |
|---|---|---|
| 1 | Требования | [ТЗ](docs/lab-01-requirements.md) |
| 2 | Архитектура и модель данных | [Отчёт](docs/reports/lab-02.md) |
| 3 | Vue: каркас и экраны | [Отчёт](docs/reports/lab-03.md) |
| 4 | Vue: компоненты и маршруты | [Отчёт](docs/reports/lab-04.md) |
| 5 | Vue: форма и список в памяти | [Отчёт](docs/reports/lab-05.md) |
| 6 | Vue-клиент API | [Отчёт](docs/reports/lab-06.md) |
| 7 | Каркас Web API | [Отчёт](docs/reports/lab-07.md) |
| 8 | REST API заявок | [Отчёт](docs/reports/lab-08.md) |
| 9 | PostgreSQL и SQL | [Отчёт](docs/reports/lab-09.md) |
| 10 | EF Core и PostgreSQL | [Отчёт](docs/reports/lab-10.md) |
| 11 | Вход и права доступа | [Отчёт](docs/reports/lab-11.md), [матрица ролей](docs/role-matrix.md) |
| 12 | Сквозная сборка Vue + API + PostgreSQL | [Отчёт](docs/reports/lab-12.md), [приёмочная проверка](docs/acceptance-check.md), [известные ограничения](docs/known-defects.md) |
| 13 | Предзащита | [Отчёт](docs/reports/lab-13.md), [чек-лист демо](docs/predefense-check.md), [пояснительная записка](docs/kursovaya-zapiska.md), [дефекты](docs/known-defects.md) |

ЛР0 посвящена настройке репозитория и не входит в основные 13 работ. ЛР1 представлена [техническим заданием](docs/lab-01-requirements.md) и [заявкой на тему](docs/project-proposal.md). Отчёты по ЛР2–13 приведены в таблице. В отчёте ЛР13 отдельно отмечены автоматические проверки и пункты, которые нужно подтвердить вручную.

## Лабораторная работа 2. Архитектура и модель данных

- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [Отчёт](docs/reports/lab-02.md)

## Лабораторная работа 3. Vue: каркас и экраны

Клиент на Vue 3 + Vite лежит в папке `frontend/`.

Открыть в браузере: http://localhost:5173/.

## Лабораторная работа 4. Vue: компоненты и маршруты
- **Главная:** `http://localhost:5173/`
- **Создание:** `http://localhost:5173/new`
- **Вход:** `http://localhost:5173/login`

## Лабораторная работа 5. Vue: форма и список в памяти

В этой работе форма создания заявки была связана с общим массивом данных. Теперь кнопка «Создать» реально добавляет новую строку в таблицу.

### Что реализовано:
- **Добавление заявки:** при отправке формы данные попадают в общий `items` (файл `src/ticketsStore.js`).
- **Автоматический номер:** новые заявки получают уникальный `id` и номер (например, `КБ-103`), статус по умолчанию — `New`.
- **Клиентская валидация:** форма проверяет, что тема от 5 до 80 символов, участок больше 0, а описание от 10 до 500 символов. При ошибке под полем появляется красный текст, и заявка не сохраняется.
- **Без перезагрузки:** используется `@submit.prevent`, поэтому нажатие Enter или кнопки «Создать» не обновляет страницу.
- **Переход на список:** после успешного создания форма очищается, а пользователь переходит на главную страницу (`/`), где сразу видит новую строку.

### Файлы:
- [Отчёт по ЛР5](docs/reports/lab-05.md)
- Хранилище данных: `frontend/src/ticketsStore.js`
- Форма создания: `frontend/src/pages/TicketNew.vue`

## Лабораторная работа 6. Vue-клиент API

В `frontend/src/api/` находятся интерфейс клиента и mock. Для локального запуска выполните:

```bash
cd frontend
npm ci
npm run dev
```

Реальный API используется по умолчанию. Для автономного показа мока явно установите `VITE_USE_MOCK=true` в `frontend/.env.local`.

## Лабораторные работы 7–12. ASP.NET Core, роли и сквозная сборка

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`
- Проверка процесса: `http://localhost:5000/health` (не проверяет создание заявки)
- Информация о приложении: `http://localhost:5000/info`

Подробный запуск, миграции, настройка секрета и сквозная проверка приведены в разделе ЛР12 ниже. Все EF-миграции применяются командой `dotnet ef database update`, затем демо-данные загружаются из `db/seed.sql`. Не запускайте `db/schema.sql` поверх нужных данных: скрипт удаляет учебные таблицы перед пересозданием. Для обновления существующей базы используйте EF migrations.

Postman-коллекция: [cable-tickets.postman_collection.json](docs/api-collection/cable-tickets.postman_collection.json).


## Лабораторная работа 11. Вход и права доступа

Для аутентификации используется один механизм: cookie ASP.NET Core. Сервер хранит только хеши паролей, созданные `PasswordHasher` из ASP.NET Identity. Идентификатор и роль берутся из claims cookie.

- **Диспетчер:** просматривает все заявки, создаёт их и назначает электромонтёра; может отменить новую заявку.
- **Электромонтёр:** видит только назначенные ему заявки; переводит свою заявку в `InProgress`, закрывает её из `InProgress` или отменяет из `New`.
- **Гость:** запросы к защищённым ресурсам получают `401`. Вошедший пользователь без нужного права получает `403`.

Начальное состояние и дальнейшие переходы сохраняются в `ticket_status_history`. Историю заявки могут читать диспетчер и назначенный электромонтёр через `GET /api/cable-tickets/{id}/history`.

Демо-учётные записи для локальной базы: `dispatcher.demo` и `electrician.demo`; учебный пароль — `Demo123!`. Не используйте его за пределами лабораторного стенда. Полная матрица: [docs/role-matrix.md](docs/role-matrix.md).

Описание заявки показывается обычной интерполяцией Vue (`{{ item.description }}`), а не `v-html`, поэтому пользовательский HTML не исполняется.

## Лабораторная работа 12. Сквозная сборка

### Требования

- Node.js 22.18+ (или 24.12+), .NET 10, PostgreSQL 18.
- Backend: `http://localhost:5000`; Swagger: `http://localhost:5000/swagger`.
- Vue: `http://localhost:5173`.
- CORS разрешает origin `http://localhost:5173` с cookie credentials.

### Подготовка и запуск

1. Запустите PostgreSQL и создайте базу `ris_cable` (например, `createdb -h localhost -p 5432 -U postgres ris_cable`).
2. В `backend/` восстановите .NET инструменты и пакеты, затем задайте строку подключения через User Secrets. Подставьте локальные учётные данные PostgreSQL:

   ```bash
   dotnet restore
   dotnet tool restore
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=ris_cable;Username=postgres;Password=ВАШ_ЛОКАЛЬНЫЙ_ПАРОЛЬ" --project .
   dotnet ef database update
   psql -d ris_cable -f ../db/seed.sql
   dotnet run
   ```

3. Во втором терминале установите и запустите frontend:

   ```bash
   cd frontend
   npm ci
   cp .env.example .env.local
   npm run dev
   ```

   В `frontend/.env.local` оставьте `VITE_USE_MOCK=false`. При изменении адреса API обновите `VITE_API_BASE_URL`; CORS origin настраивается в backend.

### Приёмочный сценарий

1. Войдите как `dispatcher.demo`, создайте заявку через Vue и назначьте `electrician.demo`.
2. Запишите `id` из ответа `POST` со статусом 201; тот же `id` и номер должны быть в таблице UI и SQL.
3. Выйдите, войдите как `electrician.demo` и переведите свою заявку в `InProgress`.
4. В PostgreSQL выполните запрос, подставив `id` из ответа:

   ```sql
   SELECT id, number, title, status, assignee_user_id, created_at
   FROM cable_tickets
   WHERE id = <ID_ИЗ_POST>;
   ```

5. Перезапустите API и убедитесь, что та же заявка доступна через GET и в UI.
6. Проверьте ограничения ролей: гость при POST получает 401; электромонтёр не создаёт заявку и не меняет чужую (403); диспетчер не переводит заявку в работу (403).

Подробная таблица «критерий — действие — UI — HTTP — SQL» находится в [docs/acceptance-check.md](docs/acceptance-check.md). Запросы с ожидаемыми кодами ответов — в [Postman-коллекции](docs/api-collection/cable-tickets.postman_collection.json). Ограничения стенда перечислены в [docs/known-defects.md](docs/known-defects.md).
