# API reference index

## Endpoint summary

| Method | Path | Controller | Action | Auth |
|--------|------|------------|--------|------|
| POST | `/Accounts` | `AccountsController` | `Post` | Administrator API key |
| POST | `/Devices` | `DevicesController` | `Post` | Administrator API key |
| GET | `/Devices/{name}` | `DevicesController` | `Get` | User API key |
| PUT | `/Devices/{name}/account` | `DevicesController` | `PutAccount` | Administrator API key |
| PUT | `/Accounts/{email}/pot-last-opened-at` | `AccountsController` | `PutPotLastOpenedAt` | User API key |
| GET | `/Accounts/next-pot` | `AccountsController` | `GetNextPot` | User API key |
| GET | `/Devices/{name}/settings` | `DevicesController` | `GetSettings` | User API key |
| PUT | `/Devices/{name}/settings` | `DevicesController` | `PutSettings` | Administrator API key |

## Controller reference

| Controller | File |
|------------|------|
| [AccountsController](./accounts.md) | |
| [DevicesController](./devices.md) | |

## Authentication

| Scheme | Header | Applies to |
|--------|--------|------------|
| Nuci API key | `Authorization` | all endpoints |
| Scanner-protection header | `X-Client-ID` | all endpoints |
| Replay-protection header | `X-Request-ID`, `X-Timestamp` | all endpoints |

## Versioning strategy

No versioning is applied to route paths or responses.

## Related

- [flows/create-account.md](../flows/create-account.md)
- [flows/get-account-by-device.md](../flows/get-account-by-device.md)
- [flows/change-device-account.md](../flows/change-device-account.md)
- [flows/get-next-pot.md](../flows/get-next-pot.md)
- [flows/update-pot-last-opened-at.md](../flows/update-pot-last-opened-at.md)
- [flows/get-device-settings.md](../flows/get-device-settings.md)
- [flows/change-device-settings.md](../flows/change-device-settings.md)
- [components/presentation.md](../components/presentation.md)
- [data-model.md](../data-model.md)
