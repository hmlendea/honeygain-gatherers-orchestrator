# Security

This document complements the root [SECURITY.md](../SECURITY.md).

## Authentication

Two shared API keys are recognised:

| Key | Used by |
|-----|---------|
| `securitySettings:administratorApiKey` | `POST /Accounts`, `POST /Devices`, `PUT /Devices/{name}/account` |
| `securitySettings:userApiKey` | `GET /Accounts/next-pot`, `PUT /Accounts/{email}/pot-last-opened-at`, `GET /Devices/{name}`, `GET /Devices/{name}/settings`, `PUT /Devices/{name}/settings` |

Requests supply the key through the `Authorization` header; Nuci API accepts a bare key or `Bearer <key>`.

Keys are validated by `NuciApiAuthorisation.ApiKey`, which normalises the `Bearer` prefix case-insensitively and compares with ordinal string equality. Invalid or missing keys raise `AuthenticationException` (401).

## Middleware security

| Middleware | Purpose |
|------------|---------|
| `NuciAPI.Middleware.ExceptionHandling` | Translates exceptions to generic error responses (no stack traces) |
| `NuciAPI.Middleware.Security` scanner protection | Bans clients matching scanner patterns (403) |
| `NuciAPI.Middleware.Security` header validation | Requires `X-Client-ID`, `X-Request-ID`, `X-Timestamp` |
| `NuciAPI.Middleware.Security` replay protection | Rejects duplicate request IDs within five minutes and stale timestamps |

## Data sensitivity

- Passwords are stored in plain text in the account JSON file and returned by `GET /Devices/{name}`; never log them.
- API keys are configuration secrets, never hardcode them in source or tracked files.
- Protect the `Data/` directory and log files with filesystem permissions.

## Hardening notes

- Serve only over HTTPS (`UseHttpsRedirection` is enabled).
- Restrict who can reach the service; any holder of an API key can read linked accounts.
- Rotate API keys by configuration and restart.
