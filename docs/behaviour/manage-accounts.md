# Behaviour: Manage accounts

## What operators can do

- Create an account with a caller-chosen GUID (`POST /Accounts`).
- Retrieve the account linked to a device by its name (`GET /Devices/{deviceName}`).
- Create or change a device's account link (`PUT /Devices/{deviceName}/account`).

## Rules

- Account identifiers are unique; duplicates are rejected (400).
- A device name is case-insensitively unique; relinking updates the existing device in place.
- An account must exist before a device can link to it (404 otherwise).
- Creation of a device happens only through the `PUT` link operation (upsert).

## Auth matrix

| Operation | Required key |
|-----------|--------------|
| `POST /Accounts` | Administrator |
| `GET /Devices/{deviceName}` | User |
| `PUT /Devices/{deviceName}/account` | Administrator |

## Outcomes

| Scenario | Result |
|----------|--------|
| Normal create | `200 OK` `SUCCESS` |
| Duplicate account id | `400 BAD_REQUEST` |
| Unknown device on read | `404 NOT_FOUND` |
| Unknown account on link | `404 NOT_FOUND` |
| Missing/invalid API key | `401 AUTHENTICATION_FAILURE` |
| Missing/invalid security headers | `400 BAD_REQUEST` / `403` (scanner protection) |
