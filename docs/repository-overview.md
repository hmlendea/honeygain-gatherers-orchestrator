# Repository overview

## Purpose

Serve safe, authenticated lookup of the HoneyGain account linked to a named device, and allow operators to manage accounts and device links.

## What this repository does

- Create and store HoneyGain accounts (GUID, e-mail, password, pot-last-opened timestamp) via `POST /Accounts`
- Retrieve the account linked to a device name via `GET /Devices/{name}` (user API key)
- Create a device linked to an account via `POST /Devices`
- Change the account linked to an existing device via `PUT /Devices/{name}/account`
- Update the pot last-opened timestamp of an existing account via `PUT /Accounts/{email}/pot-last-opened-at`
- Select the next account to open the pot for via `GET /Accounts/next-pot`
- Persist accounts and device links in local JSON files with NuciDAL

## Design constraints

- Devices are created through `POST /Devices`; `PUT /Devices/{name}/account` only relinks existing devices.
- A device references exactly one account (`DeviceDataObject.AccountId`).
- Naming is by device name (case-insensitive lookup), while the persisted `Id` is a server-generated GUID.
- API keys are shared secrets managed by configuration; no per-user identities, sessions, or authorization policies beyond those keys.

## Entry points

| Location | Role |
|----------|------|
| `HoneyGain.Orchestrator/Program.cs` | ASP.NET Core host bootstrap |
| `HoneyGain.Orchestrator/Startup.cs` | Service registration, middleware pipeline, store initialisation |
| `HoneyGain.Orchestrator/ServiceCollectionExtensions.cs` | Configuration binding, DI registration |

## Key processes

1. Startup binds configuration, validates required settings, registers services, creates missing JSON stores.
2. Requests pass Nuci API middleware: exception handling, scanner protection, logging, header validation, replay protection.
3. Controllers delegate to services after Nuci API key authorisation.
4. Services enforce uniqueness/link rules, log operations, and persist through `IFileRepository<Guid, TDataObject>`.
