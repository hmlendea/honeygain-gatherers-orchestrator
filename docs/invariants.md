# Invariants

| Invariant | Enforced by | Verified by |
|-----------|-------------|-------------|
| `apiKey` per action matches role | `AccountsController` (admin), `DevicesController.Get` (user), `DevicesController.PutAccount` (admin) | Integration tests |
| One `AccountId` per device | `DeviceDataObject.AccountId` | Type-level |
| Device link target exists | `DeviceService.ChangeDeviceAccount` (`TryGet` → `KeyNotFoundException`) | Unit/integration tests |
| Account identifiers are unique | `AccountService.AddAccount` (`ContainsId` → `ArgumentException`) | Unit tests |
| Device-name lookup is case-insensitive | `Equals(deviceName, …, OrdinalIgnoreCase)` | Unit/integration tests |
| JSON stores exist before first request | `Startup.CreateStoreIfMissing` | Startup flow |
| Required settings non-blank | `ServiceCollectionExtensions.ValidateSettings` | Factory startup in integration tests |
| Security headers valid and fresh | Nuci API header-validation + replay-protection middleware | Integration tests (`GivenMissingSecurityHeaders…`) |
| JSON identifier names map `AccountIdentifier`↔`accountId` | `JsonPropertyName("accountId")` on DTOs; data objects use raw property names | Architecture tests |
| Service methods are expression-bodied delegates | `ArchitectureTests.SourceFileConventionTests` | Architecture tests |
| Nothing references `Api.*` from `Service.Mapping` | Architecture fitness tests | Architecture tests |
