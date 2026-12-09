# Frequently asked questions

## Why is there no endpoint to create a device?

Devices are created implicitly by `PUT /Devices/{deviceName}/account`. The API intentionally exposes only three endpoints.

## Why does `PUT /Devices/{deviceName}/account` create missing devices?

Upsert keeps the permitted surface small while still letting operators register new devices by linking them.

## Can several devices share one account?

Yes. `DeviceDataObject.AccountId` is a many-to-one reference; an account may be referenced by zero or more devices.

## Can one device use several accounts at once?

No. A device has exactly one `AccountId`; changing the link replaces it. This matches the requirement that one device cannot be linked to multiple accounts.

## Why is every request rejecting with 400?

The Nuci API middleware requires `X-Client-ID`, `X-Request-ID` (uppercase GUID), and `X-Timestamp` (within five minutes). See [troubleshooting.md](./troubleshooting.md).

## Why is the password in the response?

`GET /Devices/{deviceName}` returns the linked account's credentials so the gatherer can authenticate; treat responses as confidential.

## Why is the route not `/api/accounts`?

Routing uses `[Route("[controller]")]` (`/Accounts`, `/Devices`). There is no `/api` prefix by design.

## Where is data stored?

Local JSON files at the configured `accountStorePath` and `deviceStorePath` (defaults `Data/accounts.json`, `Data/devices.json`). See [state-and-persistence.md](./state-and-persistence.md).

## How do I rotate API keys?

Update the environment/config value and restart the process; old keys stop working immediately.
