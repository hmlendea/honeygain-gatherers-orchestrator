# AccountsController

Base path: `/Accounts`

## Post (POST /Accounts)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`. Endpoint-scoped authorisation through `NuciApiController.AdminAuthorisation`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Body `email` | `string` | required | `ilarion.pintilie@nucilandia.ro` |
| Body `password` | `string` | required | `P@ssw0rd!` |
| Body `potLastOpenedAt` | `string` (date-time offset) | optional | `2023-02-14T00:00:00Z` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — account created:
```json
{
  "success": true,
  "message": "The new resource was successfully created.",
  "code": "CREATED"
}
```

Success would normally use `NuciApiSuccessResponse.Default`; this endpoint returns success information through `NuciApiController.ProcessRequest`.

### Error scenarios

| Condition | Exception | Status | Example |
|-----------|-----------|--------|---------|
| Missing/invalid body | model binding | 400 | `{"success":false,"message":"...","code":"BAD_REQUEST","hmac":null}` |
| Wrong/missing key | `AuthenticationException` | 401 | `{"success":false,"message":"The authentication has failed.","code":"AUTHENTICATION_FAILURE","hmac":null}` |

### Behaviour summary

Creates an account with a server-generated GUID identifier, the supplied e-mail, the supplied password, and the supplied pot-last-opened timestamp (if any). Clients never supply the account identifier. Writes through `JsonRepository<Guid, AccountDataObject>` and persists via `SaveChanges`. Logs `AddAccount` as started/success/failure through NuciLog with `AccountId` and `Email` structured fields (password never logged).

### Flow references

- [create-account.md](../flows/create-account.md)

## GetNextPot (GET /Accounts/next-pot)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<userApiKey>)`.

### Request

No path, query, or body parameters.

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — next account to open the pot for:
```json
{
  "accountId": "3f2504e0-4f89-11d3-9a0c-0305e82c3301",
  "email": "ilarion.pintilie@nucilandia.ro",
  "password": "P@ssw0rd!",
  "potLastOpenedAt": "2023-02-14T00:00:00Z"
}
```

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| No account, or every account already had its pot opened today | `KeyNotFoundException` | 404 |

### Behaviour summary

Selects, without mutating state, one account among those whose pot was not opened during the current UTC day; accounts whose pot last-opened timestamp is `null` are always eligible. The selected account is chosen at random with `Random.Shared`, so consecutive calls may return different accounts. The caller records the opening afterwards through `PUT /Accounts/{email}/pot-last-opened-at`. Logs `GetNextPot` as started/success/failure through NuciLog with the `AccountId` structured field (password never logged).

### Flow references

- [get-next-pot.md](../flows/get-next-pot.md)

## PutPotLastOpenedAt (PUT /Accounts/{email}/pot-last-opened-at)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<userApiKey>)`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Path `email` | `string` | required | `ilarion.pintilie@nucilandia.ro` |
| Body `potLastOpenedAt` | `string` (date-time offset) | optional; `null` or omitted clears the timestamp | `2023-02-14T00:00:00Z` |

Headers: `Authorization`, `X-Client-ID`, `X-Request-ID`, `X-Timestamp`.

### Response

**200 OK** — pot last-opened timestamp updated.

### Error scenarios

| Condition | Exception | Status |
|-----------|-----------|--------|
| Unknown account | `KeyNotFoundException` | 404 |

### Behaviour summary

Case-insensitive e-mail lookup; updates the pot last-opened timestamp of an existing account only. The pot belongs to the account, so every device linked to that account observes the same value.

### Flow references

- [update-pot-last-opened-at.md](../flows/update-pot-last-opened-at.md)
