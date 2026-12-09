# DevicesController

Base path: `/Devices`

## Post (POST /Devices)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Body `name` | `string` | required | `gatherer-alpha` |
| Body `email` | `string` | required | `ilarion.pintilie@nucilandia.ro` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — device created with a server-generated identifier.

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Duplicate device name | `ArgumentException` | 400 |
| Unknown account | `KeyNotFoundException` | 404 |

### Behaviour summary

Creates a device with a server-generated `Guid` identifier, resolving the linked account by e-mail (case-insensitive). A duplicate device name in any casing is rejected. Clients never supply the device identifier.

## Get (GET /Devices/{name})

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<userApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `name` | `string` | required | `gatherer-alpha` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — account linked to device:
```json
{
  "deviceId": "6ba7b810-9dad-11d1-80b4-00c04fd430c8",
  "name": "gatherer-alpha",
  "accountId": "3f2504e0-4f89-11d3-9a0c-0305e82c3301",
  "email": "ilarion.pintilie@nucilandia.ro",
  "password": "P@ssw0rd!"
}
```

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Unknown device | `KeyNotFoundException` | 404 |
| Referenced account missing | `KeyNotFoundException` / entity-not-found | 404 |

### Behaviour summary

Case-insensitive device-name lookup; returns the linked account's identifier, e-mail, and password. Password is returned as part of the document model — treated as client-confidential.

### Flow references

- [get-account-by-device.md](../flows/get-account-by-device.md)

## PutAccount (PUT /Devices/{name}/account)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `name` | `string` | required | `gatherer-alpha` |
| Body `email` | `string` | required | `ilarion.pintilie@nucilandia.ro` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — link created or replaced.

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Unknown account | `KeyNotFoundException` | 404 |
| Unknown device | `KeyNotFoundException` | 404 |

### Behaviour summary

Updates the account link of an existing device only. Resolves the target account by e-mail (case-insensitive) and the device by name (case-insensitive); a missing device yields `KeyNotFoundException` (404). The device remains linked to exactly one account.

### Flow references

- [change-device-account.md](../flows/change-device-account.md)
