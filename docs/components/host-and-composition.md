# Components

## Host and composition

| Symbol | File | Role |
|--------|------|------|
| `Program` | `HoneyGain.Orchestrator/Program.cs` | Builds the ASP.NET Core host |
| `Startup` | `HoneyGain.Orchestrator/Startup.cs` | Registers services, configures middleware, creates stores |
| `ServiceCollectionExtensions` | `HoneyGain.Orchestrator/ServiceCollectionExtensions.cs` | DI wiring and configuration binding |

### Composition details (`ServiceCollectionExtensions.AddCustomServices`)

| Component | Lifetime | Abstraction | Implementation |
|-----------|----------|-------------|----------------|
| `TimeProvider` | Singleton | `TimeProvider` | `TimeProvider.System` |
| Logger | Singleton | `NuciLog.Core.ILogger` | `NuciLog.NuciLogger` |
| Account repository | Singleton | `IFileRepository<Guid, AccountDataObject>` | `NuciDAL.JsonRepository<Guid, AccountDataObject>` |
| Device repository | Singleton | `IFileRepository<Guid, DeviceDataObject>` | `NuciDAL.JsonRepository<Guid, DeviceDataObject>` |
| Account service | Singleton | `IDeviceService`/`IAccountService`… </br>… | `AccountService` |
| Device service | Singleton | `IAccountService` | `DeviceService` |

No dependency-injection container beyond `Microsoft.Extensions.DependencyInjection` is used.

## Presentation

API controllers (`HoneyGain.Orchestrator.Api.Controllers`) depend on service interfaces only:

| Controller | Route | Methods | Auth key |
|------------|-------|---------|----------|
| `AccountsController` | `/Accounts` | `POST` | Administrator |
| `DevicesController` | `/Devices` | `POST`, `GET {name}`, `PUT {name}/account`, `GET {name}/settings`, `PUT {name}/settings` | Administrator / User / Administrator / User / User |

Each controller action uses `NuciApiController.ProcessRequest(request, func, authorisation)`, which validates the request, authorises the API key, extracts the HMAC token header, runs the action, and returns `Ok`.

## Application services

| Service | File | Key behaviour |
|---------|------|---------------|
| `AccountService` | `HoneyGain.Orchestrator/Service/AccountService.cs` | Adds an account with a server-generated identifier (`Guid.NewGuid()`); clients never supply the account identifier. |
| `DeviceService` | `HoneyGain.Orchestrator/Service/DeviceService.cs` | Retrieves account by device name; creates devices (`CreateDevice`, rejects duplicates with `ArgumentException`); changes links and settings of existing devices; rejects missing accounts and devices with `KeyNotFoundException`; validates device settings. |

### Link semantics

`DeviceService.CreateDevice` adds a new `DeviceDataObject` with a server-generated `Guid` and rejects duplicate names. `DeviceService.ChangeDeviceAccount` updates the `AccountId` of an existing device in place and rejects unknown devices. Because the repository key is `DeviceDataObject.Id`, renaming would change data rather than relink — only `PUT /Devices/{name}/account` relinks.

## Integration models

| Symbol | File | Shape |
|--------|------|-------|
| `AccountDataObject` | `DataAccess/DataObjects/AccountDataObject.cs` | `Guid Id`, `string Email`, `string Password`, `DateTimeOffset? PotLastOpenedAt` |
| `DeviceDataObject` | `DataAccess/DataObjects/DeviceDataObject.cs` | `Guid Id`, `string Name`, `Guid AccountId`, `DeviceSettingsDataObject Settings` |
| `DeviceSettingsDataObject` | `DataAccess/DataObjects/DeviceSettingsDataObject.cs` | `int RetryIntervalMinutes`, `string CollectingNetwork`, `int BatteryLevelLimit`, `bool AllowCollectingOnMobileDataWhileRoaming`, `List<string> WifiSsidBlacklist` |
| `Account` (domain) | `Service/Models/Account.cs` | `Guid Id`, `string Email`, `string Password`, `DateTimeOffset? PotLastOpenedAt` |
| `Device` (domain) | `Service/Models/Device.cs` | `Guid Id`, `string Name`, `Guid AccountId`, `DeviceSettings Settings` |
| `DeviceSettings` (domain) | `Service/Models/DeviceSettings.cs` | `int RetryIntervalMinutes`, `CollectingNetwork CollectingNetwork`, `int BatteryLevelLimit`, `bool AllowCollectingOnMobileDataWhileRoaming`, `IList<string> WifiSsidBlacklist` |
| `AddAccountRequest` | `Api/Requests/AddAccountRequest.cs` | `email`, `password`, `potLastOpenedAt` |
| `CreateDeviceRequest` | `Api/Requests/CreateDeviceRequest.cs` | `name`, `email`, `settings` |
| `DeviceSettingsRequest` | `Api/Requests/DeviceSettingsRequest.cs` | `retryIntervalMinutes`, `collectingNetwork`, `batteryLevelLimit`, `allowCollectingOnMobileDataWhileRoaming`, `wifiSsidBlacklist` |
| `ChangeDeviceAccountRequest` | `Api/Requests/ChangeDeviceAccountRequest.cs` | `email` |
| `UpdatePotLastOpenedAtRequest` | `Api/Requests/UpdatePotLastOpenedAtRequest.cs` | `potLastOpenedAt` |
| `GetAccountByDeviceRequest` | `Api/Requests/GetAccountByDeviceRequest.cs` | `name` |
| `GetDeviceSettingsRequest` | `Api/Requests/GetDeviceSettingsRequest.cs` | `name` |
| `GetNextPotRequest` | `Api/Requests/GetNextPotRequest.cs` | — |
| `GetAccountByDeviceResponse` | `Api/Responses/GetAccountByDeviceResponse.cs` | `deviceId`, `name`, `accountId`, `email`, `password`, `potLastOpenedAt` |
| `GetDeviceSettingsResponse` | `Api/Responses/GetDeviceSettingsResponse.cs` | `retryIntervalMinutes`, `collectingNetwork`, `batteryLevelLimit`, `allowCollectingOnMobileDataWhileRoaming`, `wifiSsidBlacklist` |
| `GetNextPotResponse` | `Api/Responses/GetNextPotResponse.cs` | `accountId`, `email`, `password`, `potLastOpenedAt` |
