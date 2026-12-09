# Configuration

## Configuration file

| File | Location |
|------|----------|
| `appsettings.json` | `HoneygainGatherersOrchestrator/appsettings.json` |

## Keys and defaults

| Section | Key | Type | Default |
|---------|-----|------|---------|
| `securitySettings` | `administratorApiKey` | string | `[[HONEYGAIN_GATHERERS_ADMINISTRATOR_API_KEY]]` |
| `securitySettings` | `userApiKey` | string | `[[HONEYGAIN_GATHERERS_USER_API_KEY]]` |
| `dataStoreSettings` | `accountStorePath` | string | `Data/accounts.json` |
| `dataStoreSettings` | `deviceStorePath` | string | `Data/devices.json` |
| `nuciLoggerSettings` | `logFilePath` | string | `logfile.log` |
| `nuciLoggerSettings` | `isFileOutputEnabled` | bool | `true` |

All four security/store keys are required and validated at startup: a blank `administratorApiKey`, `userApiKey`, `accountStorePath`, or `deviceStorePath` throws `ArgumentException` from `HoneygainGatherersOrchestrator.ServiceCollectionExtensions.ValidateSettings`.

## Binding

`ServiceCollectionExtensions.AddConfigurations` binds `SecuritySettings`, `DataStoreSettings`, and `NuciLoggerSettings` from configuration sections and registers each as a singleton.

## Sources and precedence (ASP.NET Core defaults)

1. Command-line arguments
2. Environment variables (for example `SecuritySettings__UserApiKey`)
3. `appsettings.{Environment}.json`
4. `appsettings.json`

Later providers override earlier ones. Secrets should be supplied through environment variables or a secret store, never committed as plaintext.

## Startup sequencing

`Startup.ConfigureServices` calls `AddNuciApiReplayProtection`, `AddConfigurations`, then `AddCustomServices`. Validation therefore fails before any store is created.
