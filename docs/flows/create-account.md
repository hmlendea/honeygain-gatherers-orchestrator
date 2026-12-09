# Create account flow

```mermaid
sequenceDiagram
    participant Admin
    participant Controller as AccountsController
    participant Service as AccountService
    participant Repo as Account repository
    participant Logger as NuciLog

    Admin->>Controller: POST /Accounts (admin API key)
    Controller->>Controller: ProcessRequest → authorise admin key
    Controller->>Service: AddAccount(AddAccountRequest)
    Service->>Logger: Info(AddAccount, Started, [AccountId, Email])
    Service->>Repo: ContainsId(accountId)
    alt Already exists
        Service-->>Controller: ArgumentException
        Controller-->>Admin: 400 BadRequest
    else New
        Service->>Repo: Add(AccountDataObject)
        Service->>Repo: SaveChanges()
        Service->>Logger: Info(AddAccount, Success)
        Controller-->>Admin: 200 OK
    end
```

## Notes

- Persisted key is the caller-supplied `accountId`; duplicates are rejected explicitly (they do not overwrite).
- The service logs structured fields `AccountId` and `Email`; the password is never logged.
- `NuciAPI.Middleware.ExceptionHandling` translates `ArgumentException` into `400 BadRequest` with `NuciApiErrorResponse`.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/accounts.md](../api-reference/accounts.md)
