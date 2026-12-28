# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this repository is

A teaching/comparison example: the same small domain is implemented twice, side by side — once as an **anemic** domain model and once as a **rich** one. There is no host, DI container, or entry point; all projects are class libraries (`tests/` is currently empty, and there is no test project in the solution). The point of the code is the contrast, so when you change one implementation, mirror the change in the other to keep the comparison meaningful.

Domain under study: a **SellerWarehouse** (state machine Created/Open/Closed, connects to at most one **DropoffPoint**) and a **DropoffPoint** (tracks how many seller warehouses are connected, limit 30). Use cases: create/open/close a seller warehouse, set its dropoff point, create a dropoff point.

## Build and test

```bash
dotnet build RichDomainModelExample.sln
dotnet build src/RichDomainModel/RichDomainModel.csproj   # single project
dotnet test                                                # no test projects exist yet
```

- SDK: .NET 10 (`net10.0`), `ImplicitUsings` and `Nullable` enabled in every project.
- Dependencies are declared per-project (no `Directory.Build.props` / central package management): MediatR 15.0.0, Vogen 8.0.7; data access projects add EF Core 10.0.16, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.4 and FluentMigrator 5.2.0.
- Once a test project exists, run one test with `dotnet test <project> --filter "FullyQualifiedName~<TestName>"`.

## Projects

- **`src/RichDomainModel.ValueObjects`** — Vogen-backed value objects shared by the rich model:
  - `SellerWarehouseId`, `DropoffPointId` — `[ValueObject<long>] partial struct`, compare by value, create via `.From(...)`, read `.Value`.
  - `Count` — non-negative int VO with `Increase()`/`Decrease()`, comparison operators, and a named instance `Count.Zero` from `[Instance("Zero", 0)]`. Negative values are rejected by `Validate`, so `Decrease()` below zero throws.
  - New value objects go here, not into the model project.

- **`src/AnemicDomainModel`** — deliberately procedural style:
  - `Model/SellerWarehouse`, `Model/DropoffPoint` are mutable property bags (`public ... { get; set; }`) using raw `long`/`int`, with no invariants.
  - All business logic and validation lives in the handlers. `SetDropoffPointHandler` owns the `MaxConnectedSellerWarehouses = 30` constant, increments/decrements counters, and writes several aggregates inside an explicit `ITransactionProvider` transaction; `CloseSellerWarehouseHandler` also opens a transaction.
  - IDs are raw `long`/`int`; repositories take and return those raw ids.

- **`src/RichDomainModel`** — aggregate-oriented style (the "target" implementation):
  - Aggregates encapsulate their state: `SellerWarehouse` holds a private `SellerWarehouseData`, `DropoffPoint` holds a private `DropoffPointData`. Both are immutable `record`s with `required`/`init` properties, updated with `with` and reassigned to the field.
  - Factories: `Create(request)` for new aggregates, `Restore(data, processData?)` for rehydration from storage, `GetDataToSave()` to produce the persistence model.
  - Aggregate methods take the use-case request record, verify the id matches (`VerifySellerWarehouseId` / `VerifyDropoffPoint`), and mutate internal state. Handlers only load → call the aggregate method → `Update`.
  - State transitions are enforced by the `AllowedStateTransitions` dictionary (Created→Open/Closed, Open→Closed); anything else throws `DomainException`, unless it is a no-op (already in target state).
  - Cross-aggregate connection changes are modeled as an explicit process: `ChangeDropoffPointProcessData` records the new and (optional) old dropoff point while a change is in flight. The aggregate emits domain events, and `SetDropoffPointHandler` also implements `IRequestHandler<T>` for each event, loading and updating the *other* aggregate. Events are collected in a private list and drained with `TakeEvents()`; `RichDomainModel.DataAccess.EntityFramework` drains them into the outbox. `GetChangeDropoffPointProcessDataToSave()` exposes the in-flight process for persistence.

- **`src/AnemicDomainModel.DataAccess.EntityFramework`** — EF Core + Npgsql + FluentMigrator for the anemic model (PostgreSQL schema `public`, database `domain_model`):
  - Mutable `SellerWarehouse`/`DropoffPoint` are mapped directly; snake_case configurations; `xmin` concurrency tokens.
  - Repositories load tracked entities and `EnsureTracked` compares by reference; `ITransactionProvider` wraps multi-aggregate writes.

- **`src/RichDomainModel.DataAccess.EntityFramework`** — same stack for the rich model (PostgreSQL schema `rich`, database `domain_model`):
  - `SellerWarehouseData` and `DropoffPointData` are mapped as EF entities directly; VO conversions live in `ValueObjectConverters`. The in-flight `ChangeDropoffPointProcessData` is stored in the same `seller_warehouses` row as shadow properties `change_new_dropoff_point_id` / `change_old_dropoff_point_id`.
  - Repositories load `Data` tracked and build aggregates via `Restore`; `Update` applies the new immutable `Data` with `CurrentValues.SetValues` onto the tracked row, located by key (`EnsureTracked` compares by key, because records are rebuilt with `with`), and throws `DomainException` when the row was not loaded in the same scope.
  - `Add`/`Update` drain `TakeEvents()` into the `rich.domain_events` outbox in the **same** `SaveChangesAsync` as the data, so persistence and event capture are atomic. Rows are left with `processed_at IS NULL` — outbox processing is assumed to run outside this example (no dispatcher/worker here).
  - `domain_events` columns: `outbox_message_id` (bigserial), `aggregate_type` (`seller_warehouse`/`dropoff_point`), `aggregate_id`, `event_type` (short CLR type name, see `EventTypeRegistry`), `payload` (jsonb), `created_at`, `processed_at`.
  - No explicit transactions: each `SaveChanges` is atomic, cross-aggregate consistency is eventual via the outbox.
  - Migration `M202612280002_RichInitialSchema`; DI entry points `AddRichDomainModelDataAccess` and `AddRichDomainModelMigrations`/`MigrateUp`.

## Conventions and gotchas

- File-scoped namespaces, primary constructors for handlers, nullable reference types, `record` DTOs (`XxxRequest` / `XxxResponse`) per use case.
- Each use case is a folder `UseCases/<Aggregate>/<Action>/` containing `...Request` (a record implementing `IRequest<TResponse>`), `...Response`, and `...Handler` (implements `IRequestHandler<TRequest,TResponse>`).
- Domain events derive from `IRequest` (not `INotification`), so they are meant to be sent through MediatR `Send`, not published; handler classes implement multiple `IRequestHandler<>` interfaces to handle both commands and resulting events.
- `SellerWarehouseRepositoryExtensions.GetById` / `DropoffPointRepositoryExtensions.GetById` throw `DomainException` on a missing entity — use them instead of checking `FindById` for null.
- `DropoffPoint.RemoveSellerWarehouse` deliberately does **not** verify that the warehouse was actually connected (deliberate compromise to keep aggregate boundaries small); do not "fix" it without discussing the aggregate-boundary tradeoff.
- `RichDomainModel.csproj` contains a `<Content Remove>` entry pointing at an absolute Vogen NuGet-cache path. This is a build artifact from the Vogen source generator and is intentionally harmless; changing package paths/SDK versions is a project decision, not a refactor.
