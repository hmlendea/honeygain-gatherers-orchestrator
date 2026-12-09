# Repository structure

```
HoneygainGatherersOrchestrator/
├── Api/
│   ├── Controllers/
│   │   ├── AccountsController.cs     POST /Accounts
│   │   └── DevicesController.cs      POST /Devices, GET /Devices/{name}, PUT /Devices/{name}/account
│   ├── Requests/
│   │   ├── AddAccountRequest.cs
│   │   ├── ChangeDeviceAccountRequest.cs
│   │   ├── CreateDeviceRequest.cs
│   │   └── GetAccountByDeviceRequest.cs
│   └── Responses/
│       └── GetAccountByDeviceResponse.cs
├── Configuration/
│   ├── DataStoreSettings.cs
│   └── SecuritySettings.cs
├── DataAccess/
│   └── DataObjects/
│       ├── AccountDataObject.cs
│       └── DeviceDataObject.cs
├── Logging/
│   ├── MyLogInfoKey.cs
│   └── MyOperation.cs
├── Service/
│   ├── IAccountService.cs
│   ├── AccountService.cs
│   ├── IDeviceService.cs
│   ├── DeviceService.cs
│   ├── Models/
│   │   ├── Account.cs
│   │   └── Device.cs
│   └── Mapping/
│       ├── AccountMappingExtensions.cs
│       └── DeviceMappingExtensions.cs
├── Program.cs
├── Startup.cs
└── ServiceCollectionExtensions.cs
```

## Test projects

| Project | Contents |
|---------|----------|
| `HoneygainGatherersOrchestrator.UnitTests` | `Service/AccountServiceTests`, `Service/DeviceServiceTests` |
| `HoneygainGatherersOrchestrator.IntegrationTests` | `ApiTests`, `HoneygainGatherersOrchestratorFactory` |
| `HoneygainGatherersOrchestrator.ArchitectureTests` | Fitness, project-convention, semantic, source-file, test-source checks |

## Runtime data

- `Data/accounts.json`, `Data/devices.json` — created at startup when missing (see [state-and-persistence.md](./state-and-persistence.md)).
- `logfile.log` — NuciLog file sink output (see [logging.md](./logging.md)).
