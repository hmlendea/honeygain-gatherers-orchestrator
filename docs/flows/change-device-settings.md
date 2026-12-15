# Change device settings flow

```mermaid
sequenceDiagram
    participant Client
    participant Controller as DevicesController
    participant Service as DeviceService
    participant Settings as DeviceSettings
    participant DeviceRepo as Device repository

    Client->>Controller: PUT /Devices/{name}/settings (user API key)
    Controller->>Controller: ProcessRequest → authorise user key
    Controller->>Service: ChangeDeviceSettings(name, request)
    Service->>DeviceRepo: Find(name equalsIgnoreCase)
    alt Device missing
        Service-->>Controller: KeyNotFoundException
        Controller-->>Client: 404 NotFound
    else Device exists
        Service->>Settings: Merge request values, then Validate()
        alt Invalid settings
            Settings-->>Service: ArgumentException
            Service-->>Controller: ArgumentException
            Controller-->>Client: 400 BadRequest
        else Valid settings
            Service->>DeviceRepo: Update(existing → Settings)
            Service->>DeviceRepo: SaveChanges()
            Controller-->>Client: 200 OK
        end
    end
```

## Update semantics

This endpoint updates the settings of an existing device; it never creates one. Devices are created by `POST /Devices`. Every setting is optional: the settings supplied in the request are applied and the remaining settings keep their stored values.

## Notes

- The target device must already exist; otherwise a `KeyNotFoundException` yields `404 NotFound`. Create devices with `POST /Devices`.
- The device name is matched case-insensitively and stored as supplied on first creation.
- Setting values are validated by `DeviceSettings.Validate`; an invalid value yields an `ArgumentException` and `400 BadRequest`.

## Related

- [components/application-services.md](../components/application-services.md)
- [api-reference/devices.md](../api-reference/devices.md)
