# Get account by device flow

```mermaid
sequenceDiagram
    participant Client
    participant Controller as DevicesController
    participant Service as DeviceService
    participant DeviceRepo as Device repository
    participant AccountRepo as Account repository

    Client->>Controller: GET /Devices/{deviceName} (user API key)
    Controller->>Controller: ProcessRequest → authorise user key
    Controller->>Service: GetAccountByDevice(deviceName)
    Service->>DeviceRepo: Find(name equalsIgnoreCase)
    alt No device
        Service-->>Controller: KeyNotFoundException
        Controller-->>Client: 404 NotFound
    else Device found
        Service->>AccountRepo: Get(device.AccountId)
        Service-->>Controller: GetAccountByDeviceResponse
        Controller-->>Client: 200 OK {deviceId,deviceName,accountId,email,password}
    end
```

## Notes

- Device name matching uses `StringComparison.OrdinalIgnoreCase`.
- Missing device → `KeyNotFoundException` → `404 NotFound`.
- If the device references an account that no longer exists, `JsonRepository.Get` throws; the exception handler maps missing entities to `404 NotFound` as well.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/devices.md](../api-reference/devices.md)
