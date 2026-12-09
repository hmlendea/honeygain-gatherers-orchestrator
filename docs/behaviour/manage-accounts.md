# Behaviour: Manage accounts

## What operators can do

- Create an account with a server-generated identifier (`POST /Accounts`).
- Create a device linked to an account (`POST /Devices`).
- Retrieve the account linked to a device by its name (`GET /Devices/{name}`).
- Create a device (`POST /Devices`).
- Change a device's account link (`PUT /Devices/{name}/account`).

## Rules

- Account identifiers are server-generated; clients never supply them.
- A device name is case-insensitively unique; `POST /Devices` rejects duplicates (400) and `PUT /Devices/{name}/account` relinks an existing device in place.
- An account must exist before a device can link to it (404 otherwise).
- Device creation happens only through `POST /Devices`; `PUT` never creates a device.

## Auth matrix

| Operation | Required key |
|-----------|--------------|
| `POST /Accounts` | Administrator |
| `POST /Devices` | Administrator |
| `GET /Devices/{name}` | User |
| `PUT /Devices/{name}/account` | Administrator |

## Outcomes

| Scenario | Result |
|----------|--------|
| Normal create | `200 OK` `SUCCESS` |
| Duplicate account id | `400 BAD_REQUEST` |
| Unknown device on read | `404 NOT_FOUND` |
| Unknown account on link | `404 NOT_FOUND` |
| Missing/invalid API key | `401 AUTHENTICATION_FAILURE` |
| Missing/invalid security headers | `400 BAD_REQUEST` / `403` (scanner protection) |
