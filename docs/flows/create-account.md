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
    Service->>Service: Generate accountId (Guid.NewGuid)
    Service->>Logger: Info(AddAccount, Started, [AccountId, Email])
    Service->>Repo: Add(AccountDataObject)
    Service->>Repo: SaveChanges()
    Service->>Logger: Info(AddAccount, Success)
    Controller-->>Admin: 200 OK
```

## Notes

- The persisted key is a server-generated `accountId` (`Guid.NewGuid()`); clients never supply it.
- The service logs structured fields `AccountId` and `Email`; the password is never logged.
- Invalid bodies (`ArgumentException` and validation failures) are translated by `NuciAPI.Middleware.ExceptionHandling` into `400 BadRequest` with `NuciApiErrorResponse`.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/accounts.md](../api-reference/accounts.md)
