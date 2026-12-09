# Integrations

## Internal integrations (NuGet)

### NuciAPI

Provides `NuciApiRequest`, `NuciApiSuccessResponse`, `NuciApiResponse`, `NuciApiErrorResponse`, JSON name conventions, and HMAC helpers (`SignHMAC`, `HasValidHMAC`).

### NuciAPI.Controllers

- `NuciApiController` — base controller with `ProcessRequest` overloads.
- `NuciApiAuthorisation.ApiKey(key)` — key comparison strategy used by both controllers.

### NuciAPI.Middleware.*

| Middleware | Extension | Role |
|------------|-----------|------|
| Exception handling | `UseNuciApiExceptionHandling` | Exception → error response |
| Logging | `UseNuciApiRequestLogging` | Request metadata logging |
| Security | `UseNuciApiScannerProtection`, `UseNuciApiHeaderValidation`, `UseNuciApiReplayProtection`, `AddNuciApiReplayProtection` | Request hardening |

### NuciDAL

- `IFileRepository<Guid, TDataObject>` — repository contract (add/update/find/save).
- `JsonRepository<Guid, TDataObject>` — JSON-file implementation.
- `EntityBase<Guid>` — base class supplying the `Id` property.

### NuciLog / NuciLog.Core

- `NuciLogger` implements `ILogger`.
- `MyOperation`, `MyLogInfoKey` derive from `Operation` and `LogInfoKey`.

## External integrations

The application has **no** outbound integrations with third-party services. HoneyGain itself is not called; only stored credentials are served.

## See also

- [dependencies.md](./dependencies.md)
- [logging.md](./logging.md)
