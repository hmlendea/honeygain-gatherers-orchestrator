# Integration models

## Data objects (NuciDAL persistence layer)

| Symbol | File | Fields |
|--------|------|--------|
| `AccountDataObject` | `DataAccess/DataObjects/AccountDataObject.cs` | `Id` (`Guid`), `Email` (`string`), `Password` (`string`), `PotLastOpenedAt` (`DateTimeOffset?`) |
| `DeviceDataObject` | `DataAccess/DataObjects/DeviceDataObject.cs` | `Id` (`Guid`), `Name` (`string`), `AccountId` (`Guid`), `Settings` (`DeviceSettingsDataObject`) |
| `DeviceSettingsDataObject` | `DataAccess/DataObjects/DeviceSettingsDataObject.cs` | `RetryIntervalMinutes` (`int`), `CollectingNetwork` (`string`), `BatteryLevelLimit` (`int`), `AllowCollectingOnMobileDataWhileRoaming` (`bool`), `WifiSsidBlacklist` (`List<string>`) |

`AccountDataObject` and `DeviceDataObject` inherit `NuciDAL.DataObjects.EntityBase<Guid>` so they can be stored through `IFileRepository<Guid, TDataObject>` / `JsonRepository<Guid, TDataObject>`. `DeviceSettingsDataObject` is a nested value stored within `DeviceDataObject`.

## Domain models

| Symbol | File | Fields |
|--------|------|--------|
| `Account` | `Service/Models/Account.cs` | `Id` (`Guid`), `Email` (`string`), `Password` (`string`), `PotLastOpenedAt` (`DateTimeOffset?`) |
| `Device` | `Service/Models/Device.cs` | `Id` (`Guid`), `Name` (`string`), `AccountId` (`Guid`), `Settings` (`DeviceSettings`) |
| `DeviceSettings` | `Service/Models/DeviceSettings.cs` | `RetryIntervalMinutes` (`int`), `CollectingNetwork` (`CollectingNetwork`), `BatteryLevelLimit` (`int`), `AllowCollectingOnMobileDataWhileRoaming` (`bool`), `WifiSsidBlacklist` (`IList<string>`) |
| `CollectingNetwork` | `Service/Models/CollectingNetwork.cs` | Enumeration: `Wifi`, `MobileData`, `Any` |

`DeviceSettings` also exposes the default values (`DefaultRetryIntervalMinutes`, `DefaultCollectingNetwork`, `DefaultBatteryLevelLimit`, `DefaultAllowCollectingOnMobileDataWhileRoaming`), the accepted battery limit range, and a `Validate` method.

## Mapping

The mapping extensions live under `HoneyGain.Orchestrator.Service.Mapping`:

- `AccountMappingExtensions`: `ToServiceModel`, `ToDataObject`, `ToServiceModels`, `ToDataObjects`
- `DeviceMappingExtensions`: `ToServiceModel`, `ToDataObject`, `ToServiceModels`, `ToDataObjects`
- `DeviceSettingsMappingExtensions`: `ToServiceModel`, `ToDataObject`

Each extension method takes a single source parameter (`this …`) and returns the target, with expression-bodied `new()` initialisers. Classes are `internal static`.

## Transport DTOs (NuciAPI)

| Symbol | File | JSON keys | Notes |
|--------|------|-----------|-------|
| `AddAccountRequest` | `Api/Requests/AddAccountRequest.cs` | `email`, `password`, `potLastOpenedAt` | `email`/`password` required; `potLastOpenedAt` optional; the identifier is generated server-side |
| `CreateDeviceRequest` | `Api/Requests/CreateDeviceRequest.cs` | `name`, `email`, `settings` | `name`/`email` required; `settings` optional; the device identifier is generated server-side |
| `DeviceSettingsRequest` | `Api/Requests/DeviceSettingsRequest.cs` | `retryIntervalMinutes`, `collectingNetwork`, `batteryLevelLimit`, `allowCollectingOnMobileDataWhileRoaming`, `wifiSsidBlacklist` | Nested settings object for creation and body of the settings update; omitted values keep their stored or default values |
| `ChangeDeviceAccountRequest` | `Api/Requests/ChangeDeviceAccountRequest.cs` | `email` | Identifies the target account by e-mail address |
| `UpdatePotLastOpenedAtRequest` | `Api/Requests/UpdatePotLastOpenedAtRequest.cs` | `potLastOpenedAt` | Updates the pot last-opened timestamp of an account; `null` or omitted clears it |
| `GetAccountByDeviceRequest` | `Api/Requests/GetAccountByDeviceRequest.cs` | `name` | — |
| `GetDeviceSettingsRequest` | `Api/Requests/GetDeviceSettingsRequest.cs` | `name` | — |
| `GetNextPotRequest` | `Api/Requests/GetNextPotRequest.cs` | — | Parameterless request used for the next-pot selection |
| `GetAccountByDeviceResponse` | `Api/Responses/GetAccountByDeviceResponse.cs` | `deviceId`, `name`, `accountId`, `email`, `password`, `potLastOpenedAt` | Returns linked account |
| `GetDeviceSettingsResponse` | `Api/Responses/GetDeviceSettingsResponse.cs` | `retryIntervalMinutes`, `collectingNetwork`, `batteryLevelLimit`, `allowCollectingOnMobileDataWhileRoaming`, `wifiSsidBlacklist` | Returns device settings |
| `GetNextPotResponse` | `Api/Responses/GetNextPotResponse.cs` | `accountId`, `email`, `password`, `potLastOpenedAt` | Returns the account selected to have its pot opened next |
| `GetNextPotResponse` | `Api/Responses/GetNextPotResponse.cs` | `accountId`, `email`, `password`, `potLastOpenedAt` | Returns the account selected to have its pot opened next |

All transport types inherit NuciAPI base classes (`NuciApiRequest` / `NuciApiSuccessResponse`) and provide HMAC token support (`SignHMAC`, `HasValidHMAC`).

## Configuration models

| Symbol | File | Keys |
|--------|------|------|
| `SecuritySettings` | `Configuration/SecuritySettings.cs` | `administratorApiKey`, `userApiKey` |
| `DataStoreSettings` | `Configuration/DataStoreSettings.cs` | `accountStorePath`, `deviceStorePath` |
| `NuciLoggerSettings` | package type | `logFilePath`, `isFileOutputEnabled` … |
