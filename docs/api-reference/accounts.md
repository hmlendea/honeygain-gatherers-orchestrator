# AccountsController

Base path: `/Accounts`

## Post (POST /Accounts)

### Authentication/authorisation

Nuci API key via `NuciApiAuthorisation.ApiKey(<administratorApiKey>)`. Endpoint-scoped authorisation through `NuciApiController.AdminAuthorisation`.

### Request

| Parameter | Type | Constraints | Example |
|-----------|------|-------------|---------|
| Body `accountId` | `Guid` | required | `3f2504e0-4f89-11d3-9a0c-0305e82c3301` |
| Body `email` | `string` | required | `ilarion.pintilie@nucilandia.ro` |
| Body `password` | `string` | required | `P@ssw0rd!` |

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
| Duplicate `accountId` | `ArgumentException` | 400 | `{"success":false,"message":"An account with identifier ... already exists.","code":"BAD_REQUEST","hmac":null}` |
| Missing/invalid body | model binding | 400 | `{"success":false,"message":"...","code":"BAD_REQUEST","hmac":null}` |
| Wrong/missing key | `AuthenticationException` | 401 | `{"success":false,"message":"The authentication has failed.","code":"AUTHENTICATION_FAILURE","hmac":null}` |

### Behaviour summary

Creates an account with the caller-supplied GUID, e-mail, and password. Writes through `JsonRepository<Guid, AccountDataObject>` and persists via `SaveChanges`. Logs `AddAccount` as started/success/failure through NuciLog with `AccountId` and `Email` structured fields (password never logged).

### Flow references

- [create-account.md](../flows/create-account.md)
