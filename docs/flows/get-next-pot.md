# Get next pot flow

```mermaid
sequenceDiagram
    participant Client
    participant Controller as AccountsController
    participant Service as AccountService
    participant AccountRepo as Account repository

    Client->>Controller: GET /Accounts/next-pot (user key)
    Controller->>Controller: ProcessRequest → authorise user key
    Controller->>Service: GetNextPot()
    Service->>Service: Resolve today's date from TimeProvider (UTC)
    Service->>AccountRepo: Find(potLastOpenedAt null or not today)
    alt No eligible account
        Service-->>Controller: KeyNotFoundException
        Controller-->>Client: 404 NotFound
    else Eligible accounts exist
        Service->>Service: Select a random account
        Service-->>Controller: GetNextPotResponse
        Controller-->>Client: 200 OK {accountId,email,password,potLastOpenedAt}
    end
```

## Selection semantics

The endpoint never mutates state; it only selects. Accounts whose `PotLastOpenedAt` is `null` or falls outside the current UTC day are eligible. Among the eligible accounts, one is selected with `Random.Shared`, so repeated calls may return different accounts. When every account had its pot opened today, the selection finds no candidate and the request fails with `404 NotFound`.

## Notes

- The "today" boundary is the UTC calendar day derived from `TimeProvider.GetUtcNow()`, which is deterministic in unit tests.
- The caller is expected to record the opening afterwards through `PUT /Accounts/{email}/pot-last-opened-at`; until then, the same account remains eligible.
- An empty account store also yields `404 NotFound`, because no candidate exists.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/accounts.md](../api-reference/accounts.md)