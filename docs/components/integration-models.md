# Integration models

## Data objects (NuciDAL persistence layer)

| Symbol | File | Fields |
|--------|------|--------|
| `AccountDataObject` | `DataAccess/DataObjects/AccountDataObject.cs` | `Id` (`Guid`), `Email` (`string`), `Password` (`string`) |
| `DeviceDataObject` | `DataAccess/DataObjects/DeviceDataObject.cs` | `Id` (`Guid`), `Name` (`string`), `AccountId` (`Guid`) |

Both inherit `NuciDAL.DataObjects.EntityBase<Guid>` so they can be stored through `IFileRepository<Guid, TDataObject>` / `JsonRepository<Guid, TDataObject>`.

## Domain models

| Symbol | File | Fields |
|--------|------|--------|
| `Account` | `Service/Models/Account.cs` | `Id` (`Guid`), `Email` (`string`), `Password` (`string`) |
| `Device` | `Service/Models/Device.cs` | `Id` (`Guid`), `Name` (`string`), `AccountId` (`Guid`) |

## Mapping

Both mapping extensions live under `HoneygainGatherersOrchestrator.Service.Mapping`:

- `AccountMappingExtensions`: `ToServiceModel`, `ToDataObject`, `ToServiceModels`, `ToDataObjects`
- `DeviceMappingExtensions`: `ToServiceModel`, `ToDataObject`, `ToServiceModels`, `ToDataObjects`

Each extension method takes a single source parameter (`this …`) and returns the target, with expression-bodied `new()` initialisers. Classes are `internal static`.

## Transport DTOs (NuciAPI)

| Symbol | File | JSON keys | Notes |
|--------|------|-----------|-------|
| `AddAccountRequest` | `Api/Requests/AddAccountRequest.cs` | `email`, `password` | `email`/`password` required; the identifier is generated server-side |
| `CreateDeviceRequest` | `Api/Requests/CreateDeviceRequest.cs` | `name`, `email` | `name`/`email` required; the device identifier is generated server-side |
| `ChangeDeviceAccountRequest` | `Api/Requests/ChangeDeviceAccountRequest.cs` | `email` | Identifies the target account by e-mail address |
| `GetAccountByDeviceRequest` | `Api/Requests/GetAccountByDeviceRequest.cs` | `name` | — |
| `GetAccountByDeviceResponse` | `Api/Responses/GetAccountByDeviceResponse.cs` | `deviceId`, `name`, `accountId`, `email`, `password` | Returns linked account |

All transport types inherit NuciAPI base classes (`NuciApiRequest` / `NuciApiSuccessResponse`) and provide HMAC token support (`SignHMAC`, `HasValidHMAC`).

## Configuration models

| Symbol | File | Keys |
|--------|------|------|
| `SecuritySettings` | `Configuration/SecuritySettings.cs` | `administratorApiKey`, `userApiKey` |
| `DataStoreSettings` | `Configuration/DataStoreSettings.cs` | `accountStorePath`, `deviceStorePath` |
| `NuciLoggerSettings` | package type | `logFilePath`, `isFileOutputEnabled` … |
