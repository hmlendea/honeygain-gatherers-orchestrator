# Architecture

This document complements the root [ARCHITECTURE.md](../ARCHITECTURE.md) with implementation-level detail. It does not duplicate that document.

## Layering

The service is a layered HTTP application. Dependencies point inward:

```
Api → Service → DataAccess / NuciDAL
Mapping (extensions) bridges DataAccess ↔ Service.Models
```

Enforced by `HoneygainGatherersOrchestrator.ArchitectureTests`:

| Rule | Test |
|------|------|
| Controllers must not depend on persistence entities | `ControllersShouldNotDependOnPersistenceEntities` |
| Persistence entities must not depend on services | `PersistenceEntitiesShouldNotDependOnApplicationServices` |
| Service models must not depend on entities or API | `ServiceModelsShouldNotDependOnPersistenceEntities` |
| Mapping must not depend on HTTP contracts | `MappingCodeShouldNotDependOnHttpContracts` |
| Controllers depend only on service interfaces | `ControllersShouldOnlyDependOnServiceInterfaces` |

## Composition root

- `HoneygainGatherersOrchestrator.Program` builds the host with `Startup`.
- `HoneygainGatherersOrchestrator.Startup.ConfigureServices` registers controllers and calls `AddConfigurations` + `AddCustomServices`.
- `HoneygainGatherersOrchestrator.Startup.Configure` creates missing stores, then composes the middleware pipeline.

See [components/host-and-composition.md](./components/host-and-composition.md).

## Request pipeline

Order in `Startup.Configure`:

1. `UseNuciApiExceptionHandling` — translates exceptions into Nuci API error responses.
2. `UseNuciApiScannerProtection` — bans scanning clients (returns 403).
3. `UseNuciApiRequestLogging` — structured request logging.
4. (development) Developer exception page.
5. `UseHttpsRedirection`, static files, routing.
6. `UseNuciApiHeaderValidation` — requires `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.
7. `UseNuciApiReplayProtection` — rejects replayed request IDs and stale timestamps.
8. `UseAuthorization` + `MapControllers`.

## Why no `/api` prefix

The controllers use `[Route("[controller]")]`, so routes are `/Accounts` and `/Devices`. No route collides with the Nuci API scanner-protection block list (for example `/credentials` is blocked; `/accounts` and `/devices` are not).

## State ownership

- `AccountDataObject` — owned by `AccountService`.
- `DeviceDataObject` — owned by `DeviceService` (which also reads accounts to validate links).

See [data-model.md](./data-model.md) and [state-and-persistence.md](./state-and-persistence.md).
