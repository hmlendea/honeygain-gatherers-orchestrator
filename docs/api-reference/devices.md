# DevicesController

Base path: `/Devices`

## Get (GET /Devices/{deviceName})

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<userApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `deviceName` | `string` | required | `gatherer-alpha` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — account linked to device:
```json
{
  "deviceId": "6ba7b810-9dad-11d1-80b4-00c04fd430c8",
  "deviceName": "gatherer-alpha",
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

## PutAccount (PUT /Devices/{deviceName}/account)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `deviceName` | `string` | required | `gatherer-alpha` |
| Body `accountId` | `Guid` | required | `b58f0e2d-8c1c-4f7d-9a4e-2e6f3c5d1a7b` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — link created or replaced.

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Unknown account | `KeyNotFoundException` | 404 |

### Behaviour summary

Upserts the device link: creates a device with a fresh GUID when the name is unknown; otherwise updates `AccountId` in place and persists. The device remains linked to exactly one account.

### Flow references

- [change-device-account.md](../flows/change-device-account.md)
