# Модель данных

## 1. Термины курса → термины темы

| Термин курса | Термин моей темы |
|---|---|
| Ticket | Заявка на повреждение кабеля (`CableTicket`) |
| Site | Участок сети (`NetworkSite`) |
| User | Пользователь (`User`) |
| Создаёт | Диспетчер сетей |
| Исполняет | Электромонтёр |

## 2. Сущности и поля

### CableTicket — заявка на повреждение кабеля
| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | машинный идентификатор |
| number | string | | человеческий номер («КБ-104») |
| title | string | | заголовок, 5–80 символов |
| description | string | | описание, 10–500 символов |
| status | string | | New, InProgress, Closed, Cancelled |
| siteId | int | FK → NetworkSite.id | участок сети |
| createdByUserId | int | FK → User.id | кто создал (диспетчер) |
| assigneeUserId | int, NULL | FK → User.id | электромонтёр; при создании пусто |

### NetworkSite — участок сети (справочник)
| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | идентификатор |
| name | string | | название участка |

### User — пользователь
| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | идентификатор |
| login | string | | логин |
| role | string | | Dispatcher / Electrician |

### TicketStatusHistory — история статусов

| Поле | Тип | Ключ | Описание |
|---|---|---|---|
| id | int | PK | идентификатор события |
| ticketId | int | FK → CableTicket.id | заявка |
| fromStatus | string, NULL | | предыдущее состояние; для создания пустое |
| toStatus | string | | новое состояние |
| changedByUserId | int | FK → User.id | кто выполнил переход |
| changedAt | timestamptz | | время события |

## 3. ER-диаграмма

```mermaid
erDiagram
    NetworkSite ||--o{ CableTicket : "один участок — много заявок"
    User ||--o{ CableTicket : "один пользователь создаёт много заявок"
    User ||--o{ CableTicket : "один электромонтёр назначен на много заявок"
    CableTicket ||--o{ TicketStatusHistory : "история переходов"
    User ||--o{ TicketStatusHistory : "автор события"

    NetworkSite {
        int id PK
        string name
    }
    User {
        int id PK
        string login
        string role
    }
    CableTicket {
        int id PK
        string number
        string title
        string description
        string status
        int siteId FK
        int createdByUserId FK
        int assigneeUserId FK
    }
    TicketStatusHistory {
        int id PK
        int ticketId FK
        string fromStatus
        string toStatus
        int changedByUserId FK
        datetime changedAt
    }
```

## 4. Связи словами

- Один участок сети — много заявок. Название участка хранится
  один раз в NetworkSite, в заявке — только siteId.
- Один пользователь создаёт много заявок (createdByUserId).
- Один электромонтёр может быть назначен на много заявок
  (assigneeUserId).
- У новой заявки исполнитель может отсутствовать
  (assigneeUserId = NULL), пока диспетчер не назначит.

## 5. Проверка 3НФ

Название участка сети хранится в сущности NetworkSite один раз.
Заявка CableTicket содержит только внешний ключ siteId.
При переименовании участка меняется одна строка в справочнике,
а не десятки заявок. Поэтому текст названия в заявках не
дублируется — третья нормальная форма соблюдена.
