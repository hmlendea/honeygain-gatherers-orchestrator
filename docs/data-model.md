# Data model

## Entities

### `AccountDataObject` / `Account`

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | Primary identifier (from `EntityBase<Guid>`) |
| `Email` | `string` | HoneyGain e-mail, required |
| `Password` | `string` | HoneyGain password, required; stored in plain text |
| `PotLastOpenedAt` | `DateTimeOffset?` | Date and time at which the pot was last opened; `null` when it has not been opened yet, and for accounts stored before this field existed |

### `DeviceDataObject` / `Device`

| Field | Type | Notes |
|-------|------|-------|
| `Id` | `Guid` | Primary identifier (from `EntityBase<Guid>`) |
| `Name` | `string` | Device name; lookup is case-insensitive |
| `AccountId` | `Guid` | Foreign reference to an account |
| `Settings` | `DeviceSettingsDataObject` / `DeviceSettings` | Collecting settings; see below |

### `DeviceSettingsDataObject` / `DeviceSettings`

| Field | Type | Default | Notes |
|-------|------|---------|-------|
| `RetryIntervalMinutes` | `int` | `10` | Interval between retries after a failed collection attempt; must be positive |
| `CollectingNetwork` | `string` / `CollectingNetwork` | `Any` | Persisted as the enumeration name; accepted values are `Wifi`, `MobileData`, and `Any` |
| `BatteryLevelLimit` | `int` | `50` | Percentage at or above which collecting is permitted; `1`–`100` |
| `AllowCollectingOnMobileDataWhileRoaming` | `bool` | `false` | Whether mobile-data collecting is permitted while roaming |
| `WifiSsidBlacklist` | `List<string>` / `IList<string>` | `[]` | Exact Wi-Fi SSIDs over which collecting is not permitted; entries must not be blank |

`DeviceSettings.Validate` rejects values outside those constraints. The data-object properties are initialised with the defaults, so records written before the settings existed resolve to them.

## Relationships

```mermaid
erDiagram
    ACCOUNT ||--o{ DEVICE : "is linked to"
    DEVICE ||--|| DEVICE_SETTINGS : "is configured by"
    ACCOUNT {
        guid Id PK
        string Email
        string Password
        datetime PotLastOpenedAt
    }
    DEVICE {
        guid Id PK
        string Name
        guid AccountId FK
    }
    DEVICE_SETTINGS {
        int RetryIntervalMinutes
        string CollectingNetwork
        int BatteryLevelLimit
        bool AllowCollectingOnMobileDataWhileRoaming
        list WifiSsidBlacklist
    }
```

- One account may be linked to zero or more devices.
- One device references exactly one account (`AccountId`).
- Every device has exactly one settings block; it is stored inside the device record.
- There is no referential-integrity enforcement in storage; `DeviceService` validates that the target account exists before writing a link, but nothing prevents orphaned `AccountId` values if data files are edited externally.

## Domain vs. persistence

| Layer | Type | Namespace |
|-------|------|-----------|
| Persistence | `AccountDataObject`, `DeviceDataObject`, `DeviceSettingsDataObject` | `HoneyGain.Orchestrator.DataAccess.DataObjects` |
| Domain | `Account`, `Device`, `DeviceSettings`, `CollectingNetwork` | `HoneyGain.Orchestrator.Service.Models` |
| Transport | `AddAccountRequest`, `ChangeDeviceAccountRequest`, `UpdatePotLastOpenedAtRequest`, `DeviceSettingsRequest`, `GetNextPotRequest`, `GetAccountByDeviceResponse`, `GetDeviceSettingsResponse`, `GetNextPotResponse` | `HoneyGain.Orchestrator.Api.*` |

Mapping between persistence and domain is done exclusively through `AccountMappingExtensions`, `DeviceMappingExtensions`, and `DeviceSettingsMappingExtensions` (`ToServiceModel`, `ToDataObject`, and plural variants).

## JSON shape

Files are arrays of objects serialised by NuciDAL. Key names follow the C# property names unless overridden — `AccountDataObject`, `DeviceDataObject`, and `DeviceSettingsDataObject` have no `JsonPropertyName` overrides, so the persisted keys are `Id`, `Email`, `Password`, `PotLastOpenedAt`, `Name`, `AccountId`, and a nested `Settings` object with `RetryIntervalMinutes`, `CollectingNetwork`, `BatteryLevelLimit`, `AllowCollectingOnMobileDataWhileRoaming`, and `WifiSsidBlacklist`.

## Persistence detail

See [state-and-persistence.md](./state-and-persistence.md).
