# Logging

## Framework

NuciLog (`NuciLog.NuciLogger`) implements `NuciLog.Core.ILogger` and is registered as a singleton in `HoneyGain.Orchestrator.ServiceCollectionExtensions.AddCustomServices`.

## Configuration

| Key | Default | Purpose |
|-----|---------|---------|
| `nuciLoggerSettings:logFilePath` | `logfile.log` | File sink path |
| `nuciLoggerSettings:isFileOutputEnabled` | `true` | Enables the file sink |

`NuciLoggerSettings` also carries `MinimumLevel`, `TimestampFormat`, `LogLineFormat`, `MaximumRetainedLogFiles`, and `IsWriteFailureTolerated` with package defaults.

## Operations

Defined in `HoneyGain.Orchestrator.Logging.MyOperation`:

- `AddAccount`
- `GetAccountByDevice`
- `ChangeDeviceAccount`
- `CreateDevice`
- `GetDeviceSettings`
- `ChangeDeviceSettings`
- `GetNextPot`
- `UpdatePotLastOpenedAt`

Every service call logs `OperationStatus.Started`, `OperationStatus.Success`, or `OperationStatus.Failure` with the relevant operation.

## Structured fields

Defined in `HoneyGain.Orchestrator.Logging.MyLogInfoKey`:

| Key | Sensitivity |
|-----|-------------|
| `AccountId` | non-sensitive |
| `Email` | non-sensitive |
| `DeviceId` | non-sensitive |
| `DeviceName` | non-sensitive |
| `Count` | non-sensitive |

No sensitive keys are configured — passwords and API keys are never passed to the logger.

## Request logging

`NuciAPI.Middleware.Logging.RequestLoggingMiddleware` (`UseNuciApiRequestLogging`) emits request metadata: method, path, query string, client IP, hostname, host, protocol, content type/length, accept, user agent, client ID, request ID, timestamp, and HMAC token (marked sensitive in the middleware's own keys). Those entries use the middleware's internal `MyOperation.HttpRequest`.

## Redaction

No passwords, API keys, or credentials are logged by the application's own services. The middleware marks the HMAC token as sensitive via `LogInfoKey(name, isSensitive: true)`.

## Sinks

- Console (always)
- File (`logfile.log` by default, when `isFileOutputEnabled` is true)

## Retention

NuciLog rotates the file by day; `MaximumRetainedLogFiles` controls retention (zero/default retains all). The application does not configure a custom value.

## Correlation

Nuci API records `X-Request-ID`, `X-Timestamp`, and `X-Client-ID` headers on request logs, enabling correlation across a request.

## Audit logging

There is no separate audit sink. Account and link mutations are logged through the operation-based entries above.
