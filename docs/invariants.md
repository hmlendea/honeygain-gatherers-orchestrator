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
| Device settings are bounded | `DeviceSettings.Validate` (positive retry interval, battery limit `1`–`100`, non-blank SSID entries) | Unit tests |
| Unspecified device settings use their defaults | `CreateDeviceRequest.Settings` is optional; `DeviceSettings` exposes the defaults | Unit/integration tests |
| Device settings updates preserve unspecified settings | `DeviceService.ChangeDeviceSettings` (applies only the supplied values) | Unit/integration tests |
| Pot last-opened timestamp updates affect only the named account | `AccountService.UpdatePotLastOpenedAt` (requires an existing account) | Unit/integration tests |
| Next-pot selection excludes accounts opened today | `AccountService.GetNextPot` (filters on the UTC day from `TimeProvider`) | Unit/integration tests |
| Next-pot selection returns no account when all were opened today | `AccountService.GetNextPot` (`KeyNotFoundException`) | Unit/integration tests |
| Records without settings resolve to the defaults | `DeviceSettingsDataObject` property initialisers | Data-model review |
| Service methods are expression-bodied delegates | `ArchitectureTests.SourceFileConventionTests` | Architecture tests |
| Nothing references `Api.*` from `Service.Mapping` | Architecture fitness tests | Architecture tests |
