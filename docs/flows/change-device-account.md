# Change device account flow

```mermaid
sequenceDiagram
    participant Admin
    participant Controller as DevicesController
    participant Service as DeviceService
    participant AccountRepo as Account repository
    participant DeviceRepo as Device repository

    Admin->>Controller: PUT /Devices/{deviceName}/account (admin key)
    Controller->>Controller: ProcessRequest → authorise admin key
    Controller->>Service: ChangeDeviceAccount(deviceName, request)
    Service->>AccountRepo: Find(account e-mail equalsIgnoreCase)
    alt Account missing
        Service-->>Controller: KeyNotFoundException
        Controller-->>Admin: 404 NotFound
    else Account found
        Service->>DeviceRepo: Find(name equalsIgnoreCase)
        alt Device missing
            Service->>DeviceRepo: Add(new DeviceDataObject{Id=Guid.NewGuid(),Name,AccountId})
        else Device exists
            Service->>DeviceRepo: Update(existing → AccountId=resolved account Id)
        end
        Service->>DeviceRepo: SaveChanges()
        Controller--->>Admin: 200 OK
    end
```

## Upsert semantics

This is the only endpoint that creates devices. A call with a new device name creates a device; a call with an existing device name relinks it. Because a device holds exactly one `AccountId`, no operation can link a device to multiple accounts.

## Notes

- The target account is resolved by e-mail (case-insensitive) and must already exist; otherwise a `KeyNotFoundException` yields `404 NotFound`. New devices receive a server-generated `Guid` identifier.
- The device name is matched case-insensitively and stored as supplied on first creation.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/devices.md](../api-reference/devices.md)
