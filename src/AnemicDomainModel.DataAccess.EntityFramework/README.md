# AnemicDomainModel.DataAccess.EntityFramework

EF Core (Npgsql) реализации `ISellerWarehouseRepository`, `IDropoffPointRepository` и `ITransactionProvider`
для анемичной доменной модели, плюс схема БД через FluentMigrator.

Схемой владеет **только FluentMigrator**: EF Core используется как маппер поверх существующих таблиц,
EF-миграций и `Microsoft.EntityFrameworkCore.Design` в проекте нет.

## Локальный запуск

```bash
make dev     # docker compose up -d --wait: PostgreSQL 16 на localhost:5432
make logs    # логи postgres
make down    # остановить и убрать контейнеры
```

Параметры БД из `docker-compose.yaml`: база `anemic_domain_model`, пользователь/пароль `postgres`/`postgres`.

```text
Host=localhost;Port=5432;Database=anemic_domain_model;Username=postgres;Password=postgres
```

## Миграции

```csharp
services.AddAnemicDomainModelMigrations(connectionString);

// после построения провайдера
serviceProvider.MigrateUp();
```

`MigrateUp()` создаёт scope, берёт `IMigrationRunner` и применяет все миграции из этой сборки.
Одна миграция `M202612280001_InitialSchema` создаёт `dropoff_points` и `seller_warehouses`.

## Регистрация в DI

```csharp
services.AddAnemicDomainModelDataAccess(connectionString);
```

Регистрирует scoped `AnemicDomainModelDbContext`, оба репозитория и `ITransactionProvider`.

## Особенности реализации

- **Запись сразу.** `Add`/`Update` вызывают `SaveChangesAsync` немедленно: хендлеры `Create` и `Open`
  не открывают транзакцию, поэтому отложенная запись потеряла бы данные.
- **Транзакции.** `ITransactionProvider` открывает транзакцию через `DbContext.Database.BeginTransactionAsync()`;
  `Commit()` фиксирует её, `DisposeAsync()` без commit откатывает. `SetDropoffPointHandler` и
  `CloseSellerWarehouseHandler` пишут несколько агрегатов в одной транзакции.
- **Оптимистичная конкурентность.** На обеих сущностях объявлено shadow-свойство `uint xmin`
  с `IsConcurrencyToken()` + `ValueGeneratedOnAddOrUpdate()`; Npgsql маппит его на системную колонку
  PostgreSQL `xmin`, и `DbUpdateConcurrencyException` летит из `Update` наружу как есть.
- **`Update` требует трекнутую сущность.** Сущность обязана быть получена через `FindById` в том же scope;
  иначе бросается `DomainException` — у detached-объекта нет original-значения `xmin`, и проверка
  конкурентности была бы бессмысленной.
- **Лимит 30 живёт только в хендлере.** `SetDropoffPointHandler.MaxConnectedSellerWarehouses` — единственное
  место, где проверяется лимит; в БД есть только `CHECK (connected_seller_warehouses_count >= 0)`.
- **FK — осознанное отклонение** от конвенции «no foreign keys in relational DBs» (см. `microservices.md`):
  `fk_seller_warehouses_dropoff_points` оставлен ради наглядности схемы. Хендлер и так проверяет
  существование dropoff point, поэтому для корректности работы FK не обязателен.
