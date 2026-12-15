# Behaviour: Manage accounts

## What operators can do

- Create an account with a server-generated identifier (`POST /Accounts`).
- Create a device linked to an account (`POST /Devices`).
- Retrieve the account linked to a device by its name (`GET /Devices/{name}`).
- Create a device (`POST /Devices`).
- Change a device's account link (`PUT /Devices/{name}/account`).
- Record when the pot of an account was last opened (`PUT /Accounts/{email}/pot-last-opened-at`).
- Retrieve the next account to open the pot for (`GET /Accounts/next-pot`).
- Read and change a device's collecting settings (`GET`/`PUT /Devices/{name}/settings`).

## Rules

- Account identifiers are server-generated; clients never supply them.
- The pot last-opened timestamp is stored on the account; an unknown account yields `404` and the timestamp may be cleared by omitting it.
- The next-pot selection excludes accounts whose pot was opened during the current UTC day, then selects one of the remaining accounts at random; when none remains, the request yields `404`.
- A device name is case-insensitively unique; `POST /Devices` rejects duplicates (400) and `PUT /Devices/{name}/account` relinks an existing device in place.
- An account must exist before a device can link to it (404 otherwise).
- Device creation happens only through `POST /Devices`; `PUT` never creates a device.
- Device settings are bounded: the retry interval must be positive, the battery level limit must be between `1` and `100`, and SSID blacklist entries must not be blank (400 otherwise).
- Settings updates change only the settings supplied in the request; the remaining settings keep their stored values.

## Auth matrix

| Operation | Required key |
|-----------|--------------|
| `POST /Accounts` | Administrator |
| `POST /Devices` | Administrator |
| `GET /Devices/{name}` | User |
| `PUT /Devices/{name}/account` | Administrator |
| `PUT /Accounts/{email}/pot-last-opened-at` | User |
| `GET /Accounts/next-pot` | User |
| `GET /Devices/{name}/settings` | User |
| `PUT /Devices/{name}/settings` | Administrator |

## Outcomes

| Scenario | Result |
|----------|--------|
| Normal create | `200 OK` `SUCCESS` |
| Duplicate account id | `400 BAD_REQUEST` |
| Unknown device on read | `404 NOT_FOUND` |
| Unknown account on link | `404 NOT_FOUND` |
| No account left to open the pot for | `404 NOT_FOUND` |
| Invalid device setting value | `400 BAD_REQUEST` |
| Missing/invalid API key | `401 AUTHENTICATION_FAILURE` |
| Missing/invalid security headers | `400 BAD_REQUEST` / `403` (scanner protection) |
