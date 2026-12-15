# Error handling

## Exception → HTTP mapping

Mapping is performed by `NuciAPI.Middleware.ExceptionHandling.ExceptionHandlingMiddleware`:

| Exception | Status | Code |
|-----------|--------|------|
| `BadHttpRequestException`, `FormatException`, `ArgumentException`, `ValidationException` | 400 | `BAD_REQUEST` |
| `SecurityException`, `UnauthorizedAccessException` | 403 | `UNAUTHORISED` |
| `HttpRequestException`, `TaskCanceledException`, `TimeoutException` | 503 | `SERVICE_DEPENDENCY_UNAVAILABLE` |
| `AuthenticationException` | 401 | `AUTHENTICATION_FAILURE` |
| `EntityNotFoundException`, `KeyNotFoundException` | 404 | `NOT_FOUND` |
| `EntityAlreadyExistsException` | 409 | `ALREADY_EXISTS` |
| `RequestAlreadyProcessedException` | 409 | `ALREADY_PROCESSED` |
| `NotImplementedException` | 501 | `NOT_IMPLEMENTED` |
| `OperationCanceledException` | 499 | `CLIENT_CLOSED_THE_REQUEST` |
| Any other exception | 500 | `INTERNAL_SERVER_ERROR` |

## Service-level errors

| Source | Exception | Meaning |
|--------|-----------|---------|
| `DeviceService.CreateDevice` | `ArgumentException` | Device name already exists. |
| `DeviceService.CreateDevice` | `KeyNotFoundException` | Target account not found. |
| `DeviceService.GetAccountByDevice` | `KeyNotFoundException` | Device name not found. |
| `DeviceService.ChangeDeviceAccount` | `KeyNotFoundException` | Target account not found. |
| `AccountService.UpdatePotLastOpenedAt` | `KeyNotFoundException` | Account e-mail not found. |
| `AccountService.GetNextPot` | `KeyNotFoundException` | No account remains whose pot was not opened today. |

## Log-and-rethrow

Services follow the log-and-rethrow pattern: they log `OperationStatus.Failure` with the exception and structured fields, then `throw;` to preserve the stack trace.

## Client-facing detail

Error bodies are `NuciApiErrorResponse` values: `{"success":false,"message":...,"code":...,"hmac":null}`. Stack traces and internal details are not exposed to clients.
