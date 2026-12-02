# DATABASE.md

# TaskPlanner Database Design

СУБД: SQLite

ORM: Entity Framework Core

Версия схемы: 1.0

---

# Общая схема

```text
Accounts
    │
    ├──── CalendarEvents
    │
    └──── Tasks
             │
             ├──── Reminders
             │
             └──── Categories

Settings

SyncLog
```

---

# Таблица Accounts

Подключённые учетные записи календарей.

## Назначение

Хранение параметров авторизации и типа календаря.

## Структура

```sql
CREATE TABLE Accounts
(
    Id TEXT PRIMARY KEY,

    Provider TEXT NOT NULL,

    Email TEXT NOT NULL,

    DisplayName TEXT,

    IsActive INTEGER NOT NULL,

    LastSyncUtc TEXT,

    CreatedUtc TEXT NOT NULL
);
```

---

## Provider

Допустимые значения:

```text
LOCAL

YANDEX

MAILRU

GOOGLE

OUTLOOK
```

---

# Таблица Tasks

Основная таблица задач.

## Структура

```sql
CREATE TABLE Tasks
(
    Id TEXT PRIMARY KEY,

    AccountId TEXT NOT NULL,

    Title TEXT NOT NULL,

    Description TEXT,

    Status INTEGER NOT NULL,

    Priority INTEGER NOT NULL,

    CategoryId TEXT,

    DueDateUtc TEXT,

    IsCompleted INTEGER NOT NULL,

    CreatedUtc TEXT NOT NULL,

    ModifiedUtc TEXT NOT NULL,

    Deleted INTEGER NOT NULL DEFAULT 0
);
```

---

# Статусы задач

```text
0 = New

1 = InProgress

2 = Waiting

3 = Completed

4 = Cancelled
```

---

# Приоритеты

```text
0 = Low

1 = Normal

2 = High

3 = Critical
```

---

# Таблица Categories

Категории задач.

```sql
CREATE TABLE Categories
(
    Id TEXT PRIMARY KEY,

    Name TEXT NOT NULL,

    Color TEXT,

    Icon TEXT
);
```

---

## Примеры категорий

```text
Работа

Дом

Покупки

Финансы

Семья

Обучение
```

---

# Таблица CalendarEvents

События календаря.

## Структура

```sql
CREATE TABLE CalendarEvents
(
    Id TEXT PRIMARY KEY,

    AccountId TEXT NOT NULL,

    TaskId TEXT,

    ProviderEventId TEXT,

    Title TEXT NOT NULL,

    Description TEXT,

    StartUtc TEXT NOT NULL,

    EndUtc TEXT,

    AllDay INTEGER NOT NULL,

    CreatedUtc TEXT NOT NULL,

    ModifiedUtc TEXT NOT NULL
);
```

---

## Назначение полей

### ProviderEventId

Идентификатор во внешнем календаре.

Пример:

```text
YANDEX:
ec12bc95-acde

MAILRU:
2391948

GOOGLE:
ab34de67
```

---

# Таблица Reminders

Напоминания.

## Структура

```sql
CREATE TABLE Reminders
(
    Id TEXT PRIMARY KEY,

    TaskId TEXT,

    EventId TEXT,

    ReminderTimeUtc TEXT NOT NULL,

    Triggered INTEGER NOT NULL,

    RepeatMinutes INTEGER,

    SoundFile TEXT
);
```

---

# Повтор уведомления

Значение:

```text
NULL     - не повторять

5        - каждые 5 минут

10       - каждые 10 минут

30       - каждые 30 минут
```

---

# Таблица SyncLog

История синхронизации.

## Структура

```sql
CREATE TABLE SyncLog
(
    Id TEXT PRIMARY KEY,

    AccountId TEXT NOT NULL,

    Operation TEXT NOT NULL,

    ObjectType TEXT NOT NULL,

    ObjectId TEXT NOT NULL,

    SyncDateUtc TEXT NOT NULL,

    IsSuccess INTEGER NOT NULL,

    ErrorMessage TEXT
);
```

---

# Operation

```text
CREATE

UPDATE

DELETE

SYNC
```

---

# ObjectType

```text
TASK

EVENT

REMINDER

ACCOUNT
```

---

# Таблица Settings

Настройки приложения.

## Структура

```sql
CREATE TABLE Settings
(
    Key TEXT PRIMARY KEY,

    Value TEXT
);
```

---

# Примеры значений

```text
Theme = Dark

SyncInterval = 5

NotificationSound = alarm.mp3

StartPage = Timeline
```

---

# Индексы

## Tasks

```sql
CREATE INDEX IX_Tasks_DueDate
ON Tasks(DueDateUtc);
```

```sql
CREATE INDEX IX_Tasks_Status
ON Tasks(Status);
```

```sql
CREATE INDEX IX_Tasks_Category
ON Tasks(CategoryId);
```

---

## CalendarEvents

```sql
CREATE INDEX IX_Events_StartDate
ON CalendarEvents(StartUtc);
```

---

## Reminders

```sql
CREATE INDEX IX_Reminders_Date
ON Reminders(ReminderTimeUtc);
```

---

# Временная лента

Главный экран приложения строится запросом:

```sql
SELECT
    Title,
    StartUtc
FROM CalendarEvents

UNION ALL

SELECT
    Title,
    DueDateUtc
FROM Tasks

ORDER BY 2
```

---

# Правила хранения времени

Все даты внутри базы данных:

```text
UTC
```

Пример:

```text
2026-12-02T09:30:00Z
```

Отображение пользователю:

```text
Local Time Zone
```

---

# Правила удаления

Физическое удаление не применяется.

Используется:

```text
Soft Delete
```

Поле:

```text
Deleted = 1
```

---

# Стратегия синхронизации

Каждая запись содержит:

```text
CreatedUtc

ModifiedUtc
```

При конфликте:

```text
Последнее изменение побеждает
```

---

# Будущие таблицы

Версия 1.1

```text
Attachments

TaskComments

VoiceNotes
```

---

Версия 2.0

```text
SharedUsers

Teams

Permissions
```

---

# Целевые ограничения

Максимальное количество задач:

```text
100 000+
```

Максимальное количество событий:

```text
100 000+
```

Максимальное количество напоминаний:

```text
50 000+
```

Без заметного снижения производительности на Android и Windows.


# сущность TimelineItem не как таблица, а как представление (ViewModel)
public class TimelineItem
{
    public Guid Id { get; set; }

    public TimelineItemType Type { get; set; }

    public string Title { get; set; }

    public DateTime EventTime { get; set; }

    public string SourceProvider { get; set; }

    public bool IsOverdue { get; set; }
}