# Quick start

## Requirements

- .NET SDK 10.0 or later (`net10.0`)
- Linux, macOS, or Windows

## Clone and restore

```bash
git clone https://github.com/hmlendea/honeygain-orchestrator.git
cd honeygain-orchestrator
dotnet restore
```

## Configure

Copy placeholder values in `HoneyGain.Orchestrator/appsettings.json` and replace the API keys with real secrets, or supply them through environment variables (for example `SecuritySettings__AdministratorApiKey`).

Required settings:

| Key | Purpose |
|-----|---------|
| `securitySettings:administratorApiKey` | API key for account creation and device link changes |
| `securitySettings:userApiKey` | API key for reading an account by device name |
| `dataStoreSettings:accountStorePath` | Path to `accounts.json` |
| `dataStoreSettings:deviceStorePath` | Path to `devices.json` |

## Build

```bash
dotnet build
```

## Run

```bash
dotnet run --project HoneyGain.Orchestrator/HoneyGain.Orchestrator.csproj
```

The API listens on the ASP.NET Core default URLs and projects the endpoints:

- `POST /Accounts` (administrator API key)
- `POST /Devices` (administrator API key)
- `GET /Devices/{name}` (user API key)
- `PUT /Devices/{name}/account` (administrator API key)
- `PUT /Accounts/{email}/pot-last-opened-at` (user API key)
- `GET /Accounts/next-pot` (user API key)
- `GET /Devices/{name}/settings` (user API key)
- `PUT /Devices/{name}/settings` (administrator API key)

## Test

```bash
dotnet test
```
