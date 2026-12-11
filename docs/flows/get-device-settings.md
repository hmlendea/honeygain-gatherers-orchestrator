# Get device settings flow

```mermaid
sequenceDiagram
    participant Client
    participant Controller as DevicesController
    participant Service as DeviceService
    participant DeviceRepo as Device repository

    Client->>Controller: GET /Devices/{name}/settings (user API key)
    Controller->>Controller: ProcessRequest → authorise user key
    Controller->>Service: GetDeviceSettings(name)
    Service->>DeviceRepo: Find(name equalsIgnoreCase)
    alt No device
        Service-->>Controller: KeyNotFoundException
        Controller-->>Client: 404 NotFound
    else Device found
        Service-->>Controller: GetDeviceSettingsResponse
        Controller-->>Client: 200 OK {retryIntervalMinutes,collectingNetwork,batteryLevelLimit,allowCollectingOnMobileDataWhileRoaming,wifiSsidBlacklist}
    end
```

## Notes

- Device name matching uses `StringComparison.OrdinalIgnoreCase`.
- Missing device → `KeyNotFoundException` → `404 NotFound`.
- The stored settings are returned without validation, so a device record that predates the settings resolves to the defaults.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/devices.md](../api-reference/devices.md)
