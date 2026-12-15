# State and persistence

## Stores

| Store | Setting | Default path | Repository registration |
|-------|---------|--------------|-------------------------|
| Accounts | `dataStoreSettings:accountStorePath` | `Data/accounts.json` | `IFileRepository<Guid, AccountDataObject>` |
| Devices | `dataStoreSettings:deviceStorePath` | `Data/devices.json` | `IFileRepository<Guid, DeviceDataObject>` |

Both are implemented by NuciDAL `JsonRepository<Guid, TDataObject>` (see `HoneyGain.Orchestrator.ServiceCollectionExtensions.AddCustomServices`).

## Initialisation

`HoneyGain.Orchestrator.Startup.CreateStoreIfMissing` runs once per store during `Startup.Configure`:

1. Rejects a blank path (`ArgumentException.ThrowIfNullOrWhiteSpace`.
2. Creates the containing directory when absent.
3. Writes `[]` to the file when absent.

## Read/write semantics

NuciDAL repositories load the JSON file lazily, apply in-memory mutations, and persist on `SaveChanges()`.

- `AccountService.AddAccount` generates a fresh identifier, then calls `Add`, then `SaveChanges`.
- `DeviceService.CreateDevice` generates an identifier, then calls `Add`, then `SaveChanges`.
- `DeviceService.ChangeDeviceAccount` resolves the account by e-mail, then calls `Update` on an existing device, then `SaveChanges`.
- `DeviceService.GetAccountByDevice` performs read-only `Find` and `Get`.
- `DeviceService.GetDeviceSettings` performs a read-only `Find`.
- `DeviceService.ChangeDeviceSettings` replaces the settings of an existing device, then calls `Update` and `SaveChanges`.
- `AccountService.GetNextPot` performs a read-only `Find` and selects an account without persisting anything.
- `AccountService.UpdatePotLastOpenedAt` updates the pot last-opened timestamp of an existing account, then calls `Update` and `SaveChanges`.

## Consistency

- There is no database transaction layer. Each `SaveChanges()` writes the whole file.
- Referential integrity between devices and accounts is checked by `DeviceService` before writing a link, not enforced by the store.
- Concurrent processes pointing at the same files are not coordinated; the design assumes a single instance.

See [design-decisions.md](./design-decisions.md) and [concurrency-and-scheduling.md](./concurrency-and-scheduling.md).

## Retention and deletion

The application never expires accounts, devices, or links. Operators manage retention by editing or deleting the JSON files while the service is stopped. See the root [PRIVACY.md](../PRIVACY.md).

## Backup and restore

Back up `accounts.json` and `devices.json`. Restore them while the service is stopped to avoid partial writes.
