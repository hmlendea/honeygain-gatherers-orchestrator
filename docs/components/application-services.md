# Application services

## AccountService

File: `HoneyGain.Orchestrator/Service/AccountService.cs`

Interface: `IAccountService` (same file namespace, colocated).

| Method | Input | Output | Behaviour |
|--------|-------|--------|-----------|
| `AddAccount` | `AddAccountRequest` | `void` | Rejects duplicate `AccountId` with `ArgumentException`; persists new account via `JsonRepository`; logs `MyOperation.AddAccount` start/success/failure. |

### Failure paths

| Cause | Exception | HTTP status |
|-------|-----------|-------------|
| Duplicate `AccountId` | `ArgumentException` | `400 BadRequest` |
| Missing/invalid JSON body | `NuciAPI` model binding | `400 BadRequest` |
| Invalid/missing API key | `AuthenticationException` | `401 Unauthorized` |

## DeviceService

File: `HoneyGain.Orchestrator/Service/DeviceService.cs`

Interface: `IDeviceService`.

| Method | Input | Output | Behaviour |
|--------|-------|--------|-----------|
| `GetAccountByDevice` | `string name` | `GetAccountByDeviceResponse` | Case-insensitive device lookup; gets the linked account. |
| `CreateDevice` | `CreateDeviceRequest` | `void` | Creates a device with a server-generated identifier; rejects duplicate names; validates account existence. |
| `ChangeDeviceAccount` | `string name`, `ChangeDeviceAccountRequest` | `void` | Relinks an existing device; validates device and account existence. |
| `GetDeviceSettings` | `string name` | `GetDeviceSettingsResponse` | Case-insensitive device lookup; returns the stored collecting settings. |
| `ChangeDeviceSettings` | `string name`, `DeviceSettingsRequest` | `void` | Updates the settings of an existing device; only supplied settings are changed; validates the resulting settings. |
| `UpdatePotLastOpenedAt` | `string email`, `UpdatePotLastOpenedAtRequest` | `void` | Updates the pot last-opened timestamp of an existing account. |
| `GetNextPot` | — | `GetNextPotResponse` | Selects a random account whose pot was not opened during the current UTC day; throws `KeyNotFoundException` when no account remains. |

### Failure paths

| Cause | Exception | HTTP status |
|-------|-----------|-------------|
| Duplicate device name | `ArgumentException` | `400 BadRequest` |
| Unknown device | `KeyNotFoundException` | `404 NotFound` |
| Unknown account | `KeyNotFoundException` | `404 NotFound` |
| No account left to open the pot for | `KeyNotFoundException` | `404 NotFound` |
| Invalid or unsupported setting value | `ArgumentException` | `400 BadRequest` |

## Shared helpers

- Mapping extensions (`AccountMappingExtensions`, `DeviceMappingExtensions`, `DeviceSettingsMappingExtensions`) convert between data objects (`DataAccess.DataObjects`) and domain models (`Service.Models`) — internal, static methods.
- Logging keys (`MyLogInfoKey.AccountId`, `Email`, `DeviceId`, `DeviceName`, `Count`) and operations (`MyOperation.AddAccount`, `GetAccountByDevice`, `ChangeDeviceAccount`, `CreateDevice`, `GetDeviceSettings`, `ChangeDeviceSettings`, `GetNextPot`, `UpdatePotLastOpenedAt`) are emitted by each service call.
- `DeviceSettings.Validate` rejects a non-positive retry interval, a battery level limit outside `1`–`100`, and blank Wi-Fi SSID blacklist entries.
