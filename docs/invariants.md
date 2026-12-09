# Invariants

| Invariant | Enforced by | Verified by |
|-----------|-------------|-------------|
| `apiKey` per action matches role | `AccountsController` (admin), `DevicesController.Get` (user), `DevicesController.PutAccount` (admin) | Integration tests |
| One `AccountId` per device | `DeviceDataObject.AccountId` | Type-level |
| Device link target exists | `DeviceService.ChangeDeviceAccount` (resolve by e-mail and existing device → `KeyNotFoundException`) | Unit/integration tests |
| Device names are unique | `DeviceService.CreateDevice` (`Find` by name → `ArgumentException`) | Unit/integration tests |
| Account and device identifiers are server-generated | `Guid.NewGuid()` in `AccountService.AddAccount` and `DeviceService.ChangeDeviceAccount` | Unit/integration tests |
| Device-name lookup is case-insensitive | `Equals(name, …, OrdinalIgnoreCase)` | Unit/integration tests |
| JSON stores exist before first request | `Startup.CreateStoreIfMissing` | Startup flow |
| Required settings non-blank | `ServiceCollectionExtensions.ValidateSettings` | Factory startup in integration tests |
| Security headers valid and fresh | Nuci API header-validation + replay-protection middleware | Integration tests (`GivenMissingSecurityHeaders…`) |
| JSON identifier names map `AccountIdentifier`↔`accountId` | `JsonPropertyName("accountId")` on DTOs; data objects use raw property names | Architecture tests |
| Service methods are expression-bodied delegates | `ArchitectureTests.SourceFileConventionTests` | Architecture tests |
| Nothing references `Api.*` from `Service.Mapping` | Architecture fitness tests | Architecture tests |
