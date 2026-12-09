# Design decisions

| Decision | Rationale | Consequence |
|----------|-----------|-------------|
| Server-generated `Guid` identifiers | The server owns identity; clients must not invent keys that later collide or leak into other systems. | Account and device IDs are generated with `Guid.NewGuid()`; clients identify accounts by e-mail when linking. |
| No `/api/` prefix | Keeps routes short; the Nuci API scanner-protection block list bans exact paths such as `/credentials` but not `/accounts` or `/devices`. | Controllers use `[Route("[controller]")]`. |
| `account` naming | The user requested `account` instead of `credential` for routes, models, and data objects. | Types, routes, settings (`accountStorePath`, `Data/accounts.json`), and tests all use `account`. |
| One `AccountId` per device | Models "one device → one account; many devices → one account". | Relinking overwrites `AccountId`; no multi-link is representable. |
| Separate `POST` and `PUT` | Creation and mutation are distinct resources and verbs; `POST /Devices` creates a device, `PUT /Devices/{name}/account` only relinks an existing one. | `POST` rejects duplicate names and `PUT` rejects unknown devices. |
| One credential per device lookup | `GET /Devices/{name}` returns a single `GetAccountByDeviceResponse`. | Device-name lookups return a single linked account. |
| Plain-text passwords | HoneyGain authentication needs the original password. | Files must be protected; passwords are never logged. |
| Singleton services and repositories | Simplest correct wiring for a single-instance file-backed service. | Not safe for multiple processes sharing the same JSON files. |
| JSON stores filled with `[]` at startup | Avoids null reads and lets NuciDAL load empty collections. | Operators can pre-create files with `[]`. |
| NuciAPI shared contracts | Consistent envelope (`success`, `message`, `code`, `hmac`) and API-key auth across Nuci services. | Clients must send the Nuci security headers. |
