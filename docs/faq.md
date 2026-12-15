# Frequently asked questions

## How are devices created?

Devices are created explicitly with `POST /Devices`, which links the new device to an existing account identified by e-mail.

## Does `PUT /Devices/{name}/account` create missing devices?

No. `PUT` only relinks an existing device and returns `404 NotFound` when the device does not exist. Use `POST /Devices` to create one.

## Can several devices share one account?

Yes. `DeviceDataObject.AccountId` is a many-to-one reference; an account may be referenced by zero or more devices.

## Can one device use several accounts at once?

No. A device has exactly one `AccountId`; changing the link replaces it. This matches the requirement that one device cannot be linked to multiple accounts.

## Why is every request rejecting with 400?

The Nuci API middleware requires `X-Client-ID`, `X-Request-ID` (uppercase GUID), and `X-Timestamp` (within five minutes). See [troubleshooting.md](./troubleshooting.md).

## Why is the password in the response?

`GET /Devices/{name}` returns the linked account's credentials so the collector can authenticate; treat responses as confidential.

## Why is the route not `/api/accounts`?

Routing uses `[Route("[controller]")]` (`/Accounts`, `/Devices`). There is no `/api` prefix by design.

## Where is data stored?

Local JSON files at the configured `accountStorePath` and `deviceStorePath` (defaults `Data/accounts.json`, `Data/devices.json`). See [state-and-persistence.md](./state-and-persistence.md).

## How is the next pot account selected?

`GET /Accounts/next-pot` excludes every account whose pot was opened during the current UTC day, then selects one of the remaining accounts at random. When no account remains, it returns `404 NotFound`.

## How do I rotate API keys?

Update the environment/config value and restart the process; old keys stop working immediately.
