БарсГрупп — лабораторные работы

Студент: Чудновская Яна Владимировна  
Группа: ТРИС-3-23  
Курс: 4

Тема

Учет состояния сети с прогнозированием потенциальных проблем 
(подсистема «Управление техническим обслуживанием» АО «Казахтелеком»)
Подходящая тема из списка №14. Повреждение кабеля



## Стек

- Vue 3
- ASP.NET Core
- PostgreSQL
Структура репозитория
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

ЛР6–10 содержат исходники и отчёты с фактическими результатами проверок. В отчёте ЛР6 пояснено, почему mock не отображает HTTP-трафик в Network.

## Лабораторная работа 2. Архитектура и модель данных

- [Архитектура](docs/architecture.md)
- [Модель данных](docs/data-model.md)
- [Контракт API](docs/api-contract.md)
- [Матрица требований](docs/requirements-matrix.md)
- [Отчёт](docs/reports/lab-02.md)

## Лабораторная работа 3. Vue: каркас и экраны

Клиент на Vue 3 + Vite лежит в папке `frontend/`.

Открыть в браузере: http://localhost:5173).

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

## Лабораторные работы 7–10. ASP.NET Core и PostgreSQL

- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`
- Проверка процесса: `http://localhost:5000/health` (не проверяет создание заявки)
- Информация о приложении: `http://localhost:5000/info`

После установки PostgreSQL выполните из папки `backend`:

```bash
dotnet restore
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=ris_cable;Username=postgres;Password=YOUR_PASSWORD" --project .
dotnet ef database update
psql -d ris_cable -f ../db/seed.sql
dotnet run
```

После установки обновите базу обеими миграциями (`InitialCreate` и `IssueFixes`). SQL-схема, тестовые данные и запросы находятся в `db/`. `db/schema.sql` пересоздаёт учебные таблицы и удаляет прежние данные; для сохранения базы используйте EF migrations.

Postman-коллекция: [cable-tickets.postman_collection.json](docs/api-collection/cable-tickets.postman_collection.json).


### Авторизация и роли

Вход использует cookie с хешем пароля ASP.NET Core Identity. Демо-учётные записи: `dispatcher.demo` и `electrician.demo`, пароль `Demo123!`. Матрица доступов описана в [docs/role-matrix.md](docs/role-matrix.md). Frontend отправляет cookie с каждым запросом; для разработки разрешён CORS origin `http://localhost:5173`. Для мока явно установите `VITE_USE_MOCK=true` в `frontend/.env.local`.
