# DevicesController

Base path: `/Devices`

## Post (POST /Devices)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Body `name` | `string` | required | `collector-alpha` |
| Body `email` | `string` | required | `ilarion.pintilie@nucilandia.ro` |
| Body `settings` | `object` | optional; omitted settings use their defaults | see [settings fields](#settings-fields) |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Settings fields

| Field | Type | Constraints | Default |
|-------|------|-------------|---------|
| `retryIntervalMinutes` | `int` | positive | `10` |
| `collectingNetwork` | `string` | `Wifi`, `MobileData`, or `Any` (case-insensitive) | `Any` |
| `batteryLevelLimit` | `int` | between `1` and `100` | `50` |
| `allowCollectingOnMobileDataWhileRoaming` | `bool` | — | `false` |
| `wifiSsidBlacklist` | `string[]` | exact SSID strings; entries must not be blank | `[]` |

### Response

**200 OK** — device created with a server-generated identifier.

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Duplicate device name | `ArgumentException` | 400 |
| Unknown account | `KeyNotFoundException` | 404 |
| Invalid setting value | `ArgumentException` | 400 |

### Behaviour summary

Creates a device with a server-generated `Guid` identifier, resolving the linked account by e-mail (case-insensitive). A duplicate device name in any casing is rejected. Clients never supply the device identifier. Any omitted setting is stored with its default value.

## Get (GET /Devices/{name})

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<userApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `name` | `string` | required | `collector-alpha` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — account linked to device:
```json
{
  "deviceId": "6ba7b810-9dad-11d1-80b4-00c04fd430c8",
  "name": "collector-alpha",
  "accountId": "3f2504e0-4f89-11d3-9a0c-0305e82c3301",
  "email": "ilarion.pintilie@nucilandia.ro",
  "password": "P@ssw0rd!",
  "potLastOpenedAt": "2023-02-14T00:00:00Z"
}
```

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Unknown device | `KeyNotFoundException` | 404 |
| Referenced account missing | `KeyNotFoundException` / entity-not-found | 404 |

### Behaviour summary

Case-insensitive device-name lookup; returns the linked account's identifier, e-mail, password, and pot-last-opened timestamp (`null` when the pot has not been opened yet). Password is returned as part of the document model — treated as client-confidential.

### Flow references

- [get-account-by-device.md](../flows/get-account-by-device.md)

## PutAccount (PUT /Devices/{name}/account)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `name` | `string` | required | `collector-alpha` |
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

## GetSettings (GET /Devices/{name}/settings)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<userApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `name` | `string` | required | `collector-alpha` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — collecting settings stored for the device:
```json
{
  "retryIntervalMinutes": 10,
  "collectingNetwork": "Any",
  "batteryLevelLimit": 50,
  "allowCollectingOnMobileDataWhileRoaming": false,
  "wifiSsidBlacklist": []
}
```

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Unknown device | `KeyNotFoundException` | 404 |

### Behaviour summary

Case-insensitive device-name lookup; returns the collecting settings stored for the device. Settings values are canonicalised from the stored record; records created before the setting existed resolve to the defaults.

### Flow references

- [get-device-settings.md](../flows/get-device-settings.md)

## PutSettings (PUT /Devices/{name}/settings)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `name` | `string` | required | `collector-alpha` |
| Body `retryIntervalMinutes` | `int` | optional; positive | `15` |
| Body `collectingNetwork` | `string` | optional; `Wifi`, `MobileData`, or `Any` (case-insensitive) | `Wifi` |
| Body `batteryLevelLimit` | `int` | optional; between `1` and `100` | `80` |
| Body `allowCollectingOnMobileDataWhileRoaming` | `bool` | optional | `true` |
| Body `wifiSsidBlacklist` | `string[]` | optional; entries must not be blank | `["HomeNetwork"]` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — settings updated.

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Unknown device | `KeyNotFoundException` | 404 |
| Invalid setting value | `ArgumentException` | 400 |

### Behaviour summary

Case-insensitive device-name lookup; updates the collecting settings of an existing device only. Only the settings supplied in the request are changed; the remaining settings keep their stored values. Invalid values are rejected.

### Flow references

- [change-device-settings.md](../flows/change-device-settings.md)
