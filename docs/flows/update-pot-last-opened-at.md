# Update pot last-opened-at flow

```mermaid
sequenceDiagram
    participant Client
    participant Controller as AccountsController
    participant Service as AccountService
    participant AccountRepo as Account repository

    Client->>Controller: PUT /Accounts/{email}/pot-last-opened-at (user key)
    Controller->>Controller: ProcessRequest → authorise user key
    Controller->>Service: UpdatePotLastOpenedAt(email, request)
    Service->>AccountRepo: Find(email equalsIgnoreCase)
    alt Account missing
        Service-->>Controller: KeyNotFoundException
        Controller-->>Client: 404 NotFound
    else Account exists
        Service->>AccountRepo: Update(account → PotLastOpenedAt)
        Service->>AccountRepo: SaveChanges()
        Controller-->>Client: 200 OK
    end
```

## Update semantics

This endpoint updates the pot last-opened timestamp of an existing account; it never creates an account. Accounts are created by `POST /Accounts`. The timestamp may be supplied as `null` (or omitted) to clear it.

## Notes

- The target account must already exist; otherwise a `KeyNotFoundException` yields `404 NotFound`. Create accounts with `POST /Accounts`.
- The e-mail address is matched case-insensitively.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/accounts.md](../api-reference/accounts.md)
