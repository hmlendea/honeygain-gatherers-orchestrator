# Change device account flow

```mermaid
sequenceDiagram
    participant Admin
    participant Controller as DevicesController
    participant Service as DeviceService
    participant AccountRepo as Account repository
    participant DeviceRepo as Device repository

    Admin->>Controller: PUT /Devices/{name}/account (admin key)
    Controller->>Controller: ProcessRequest → authorise admin key
    Controller->>Service: ChangeDeviceAccount(name, request)
    Service->>AccountRepo: Find(account e-mail equalsIgnoreCase)
    alt Account missing
        Service-->>Controller: KeyNotFoundException
        Controller-->>Admin: 404 NotFound
    else Account found
        Service->>DeviceRepo: Find(name equalsIgnoreCase)
        alt Device missing
            Service-->>Controller: KeyNotFoundException
            Controller-->>Admin: 404 NotFound
        else Device exists
            Service->>DeviceRepo: Update(existing → AccountId=resolved account Id)
            Service->>DeviceRepo: SaveChanges()
            Controller--->>Admin: 200 OK
        end
    end
```

## Update semantics

This endpoint only relinks an existing device; it never creates one. Devices are created by `POST /Devices`. Because a device holds exactly one `AccountId`, no operation can link a device to multiple accounts.

## Notes

- The target account is resolved by e-mail (case-insensitive) and must already exist; otherwise a `KeyNotFoundException` yields `404 NotFound`.
- The target device must already exist; otherwise a `KeyNotFoundException` yields `404 NotFound`. Create devices with `POST /Devices`.
- The device name is matched case-insensitively and stored as supplied on first creation.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/devices.md](../api-reference/devices.md)
