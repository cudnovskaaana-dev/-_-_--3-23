# Контракт API

Базовый адрес разработки: `http://localhost:5000`. Авторизация — защищённая HttpOnly cookie; клиент передаёт её с `credentials: include`.

| Метод и путь | Назначение | Успех | Ошибка |
|---|---|---|---|
| POST /api/auth/login | Вход: login/password | 200 и cookie | 401 |
| POST /api/auth/logout | Выход | 204 | 401 |
| GET /api/auth/me | Текущий пользователь | 200 | 401 |
| GET /api/network-sites | Справочник участков | 200 | 401 |
| GET /api/cable-tickets | Список (диспетчер: все, электромонтёр: назначенные ему) | 200 | 401 |
| GET /api/cable-tickets/{id} | Одна заявка | 200 | 401, 403, 404 |
| GET /api/cable-tickets/{id}/history | История статусов заявки | 200 | 401, 403, 404 |
| POST /api/cable-tickets | Создать (диспетчер) | 201 | 400, 401, 403 |
| PATCH /api/cable-tickets/{id}/assignee | Назначить (диспетчер) | 200 | 400, 401, 403, 404, 409 |
| PATCH /api/cable-tickets/{id}/status | Смена статуса | 200 | 400, 401, 403, 404, 409 |

Успешный DTO заявки: `id, number, title, description, status, siteId, siteName, createdByUserId, assigneeUserId, assigneeLogin, createdAt`. Номер вычисляется PostgreSQL из id. Ошибки возвращаются в формате ProblemDetails: `type,title,status,detail`.

Переходы: назначенный электромонтёр меняет статус только своей заявки — New → InProgress, New → Cancelled, InProgress → Closed. Диспетчер создаёт и назначает заявки; из статусов ему доступна только отмена новой заявки (New → Cancelled). Попытка диспетчера начать или закрыть заявку возвращает 403. Создание записывает исходное состояние `New`; каждый дальнейший переход сохраняется в `ticket_status_history`. История доступна диспетчеру и назначенному исполнителю через GET `/api/cable-tickets/{id}/history`.


Пример DTO в ответе 201 (дата и отображаемые названия связей присутствуют):

```json
{
  "id": 17,
  "number": "КБ-117",
  "title": "Обрыв кабеля на участке Астана-Центр",
  "description": "После земляных работ пропал сигнал на линии.",
  "status": "New",
  "siteId": 1,
  "siteName": "Астана-Центр",
  "createdByUserId": 1,
  "assigneeUserId": null,
  "assigneeLogin": null,
  "createdAt": "2026-11-30T10:15:00Z"
}
```
