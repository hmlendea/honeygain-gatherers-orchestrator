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

## PutPotLastOpenedAt (PUT /Accounts/{email}/pot-last-opened-at)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`.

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
