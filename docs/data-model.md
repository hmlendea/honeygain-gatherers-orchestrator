# Data model

## Entities

### `AccountDataObject` / `Account`

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | Primary identifier (from `EntityBase<Guid>`) |
| `Email` | `string` | HoneyGain e-mail, required |
| `Password` | `string` | HoneyGain password, required; stored in plain text |

### `DeviceDataObject` / `Device`

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | Primary identifier (from `EntityBase<Guid>`) |
| `Name` | `string` | Device name; lookup is case-insensitive |
| `AccountId` | `Guid` | Foreign reference to an account |

## Relationships

```mermaid
erDiagram
    ACCOUNT ||--o{ DEVICE : "is linked to"
    ACCOUNT {
        guid Id PK
        string Email
        string Password
    }
    DEVICE {
        guid Id PK
        string Name
        guid AccountId FK
    }
```

- One account may be linked to zero or more devices.
- One device references exactly one account (`AccountId`).
- There is no referential-integrity enforcement in storage; `DeviceService` validates that the target account exists before writing a link, but nothing prevents orphaned `AccountId` values if data files are edited externally.

## Domain vs. persistence

| Layer | Type | Namespace |
|-------|------|-----------|
| Persistence | `AccountDataObject`, `DeviceDataObject` | `HoneygainGatherersOrchestrator.DataAccess.DataObjects` |
| Domain | `Account`, `Device` | `HoneygainGatherersOrchestrator.Service.Models` |
| Transport | `AddAccountRequest`, `ChangeDeviceAccountRequest`, `GetAccountByDeviceResponse` | `HoneygainGatherersOrchestrator.Api.*` |

Mapping between persistence and domain is done exclusively through `AccountMappingExtensions` and `DeviceMappingExtensions` (`ToServiceModel`, `ToDataObject`, and plural variants).

## JSON shape

Files are arrays of objects serialised by NuciDAL. Key names follow the C# property names unless overridden — `AccountDataObject` and `DeviceDataObject` have no `JsonPropertyName` overrides, so the persisted keys are `Id`, `Email`, `Password`, `Name`, and `AccountId`.

## Persistence detail

See [state-and-persistence.md](./state-and-persistence.md).
