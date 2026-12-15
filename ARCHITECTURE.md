# HoneyGain Orchestrator Architecture

This document describes the current architecture of HoneyGain Orchestrator, an authenticated ASP.NET Core REST API that stores HoneyGain accounts and links device names to them. It covers the deployed service, its components, persistence, interfaces, and operational constraints.

## 📑 Table of Contents

- [Purpose](#purpose)
- [System Context](#system-context)
- [Architectural Style](#architectural-style)
- [Runtime Process](#runtime-process)
- [Components](#components)
- [Architectural Areas](#architectural-areas)
  - [API](#api)
  - [Service](#service)
  - [DataAccess](#dataaccess)
  - [Settings](#settings)
  - [Logging](#logging)
- [Data Architecture](#data-architecture)
- [Interfaces and Integrations](#interfaces-and-integrations)
- [Key Processes](#key-processes)
  - [Create an Account](#create-an-account)
  - [Read Accounts by Device Name](#read-accounts-by-device-name)
  - [Change the Account Linked to a Device](#change-the-account-linked-to-a-device)
  - [Update the Pot Last-Opened Timestamp](#update-the-pot-last-opened-timestamp)
  - [Select the Next Account for the Pot](#select-the-next-account-for-the-pot)
  - [Read and Change Device Settings](#read-and-change-device-settings)
- [Cross-Cutting Concerns](#cross-cutting-concerns)
  - [Security and Privacy](#security-and-privacy)
  - [Error Handling](#error-handling)
  - [Observability](#observability)
  - [Configuration](#configuration)
- [Dependency Direction and Rules](#dependency-direction-and-rules)
- [External Dependencies](#external-dependencies)
- [Deployment and Operations](#deployment-and-operations)
- [Compatibility Contracts](#compatibility-contracts)
- [Testing and Verification](#testing-and-verification)
- [Design Constraints](#design-constraints)
- [Source Map](#source-map)
- [Related Documentation](#related-documentation)

## 🎯 Purpose

HoneyGain Orchestrator is responsible for storing HoneyGain accounts and maintaining the association between device names and those accounts, together with each device's collecting settings and each account's pot last-opened timestamp. It exposes a small HTTP API for provisioning accounts, retrieving the accounts linked to a device, reassigning a device to a different account, selecting the next account whose pot should be opened, updating the pot last-opened timestamp, and reading or changing device settings. The document targets maintainers and operators who need to understand ownership, runtime processes, and change-sensitive contracts.

## 🌐 System Context

The service sits between provisioning tools and collector clients, persisting all state in local JSON files.

```mermaid
flowchart LR
    Administrator["Administrator or provisioning tool"]
    Collector["Collector client"]
    API["HoneyGain Orchestrator"]
    AccountStore[("accounts.json")]
    DeviceStore[("devices.json")]

    Administrator -->|"POST /Accounts, PUT /Devices/{name}/account, PUT /Devices/{name}/settings"| API
    Collector -->|"GET /Accounts/next-pot, PUT /Accounts/{email}/pot-last-opened-at, GET /Devices/{name}, GET /Devices/{name}/settings"| API
    API -->|"read/write accounts"| AccountStore
    API -->|"read/write device links and settings"| DeviceStore
```

The principal external boundaries are:
- **Administrator or provisioning tool:** Sends account creation, device link change, and device settings change requests authorised with the administrator API key.
- **Collector client:** Sends next-pot selection, pot last-opened timestamp update, account retrieval, and device settings retrieval requests authorised with the user API key.
- **Account store:** JSON file holding account records, owned by the API.
- **Device store:** JSON file holding device link records and device settings, owned by the API.

## 🏗️ Architectural Style

The service is a layered HTTP service. Controllers translate HTTP requests into service calls, services enforce domain rules and orchestrate repositories, and NuciDAL repositories persist data objects as JSON. Mapping extensions translate between data objects and domain models.

```mermaid
flowchart TD
    Controllers["Api.Controllers"] --> Services["Service"]
    Services --> Repositories["NuciDAL Repositories"]
    Services --> Mapping["Service.Mapping"]
    Services --> Models["Service.Models"]
    Mapping --> DataObjects["DataAccess.DataObjects"]
    Mapping --> Models
    Controllers --> Requests["Api.Requests / Api.Responses"]
```

The principal architecture boundaries are:
- **Api:** HTTP contract, authorisation, and request processing through the Nuci API controller base.
- **Service:** Domain rules, orchestration, and logging.
- **Service.Mapping:** Translation between data objects and domain models.
- **DataAccess.DataObjects:** Persisted entities.
- **Configuration:** Bound configuration sections.

## 🔄 Runtime Process

```mermaid
flowchart TD
    Start["Program.Main"] --> Host["Generic Host builds the web host"]
    Host --> Startup["Startup.ConfigureServices binds settings and registers services"]
    Startup --> Stores["Startup.Configure ensures the JSON stores exist"]
    Stores --> Pipeline["Middleware pipeline is composed"]
    Pipeline --> Requests["Requests are routed to controllers"]
    Requests --> Services["Services use repositories"]
    Services --> Persist["Repositories persist JSON files"]
```

The principal runtime sequence is:
1. `Program.Main` creates and runs the host.
2. `Startup.ConfigureServices` binds configuration sections and registers services and repositories.
3. `Startup.Configure` creates the account and device stores when missing and composes the middleware pipeline.
4. Requests are routed to controllers, which authorise and delegate to services.
5. Services use NuciDAL repositories to read and write the JSON stores.

## 🧩 Components

| Component | Responsibility | Principal Dependencies | Lifetime or Ownership |
|-----------|----------------|------------------------|-----------------------|
| `AccountsController` | Create accounts, select the next account for the pot, and update pot last-opened timestamps | `IAccountService`, `SecuritySettings` | Per request |
| `DevicesController` | Read accounts by device name and read or change device links and settings | `IDeviceService`, `SecuritySettings` | Per request |
| `AccountService` | Enforce account uniqueness, persist accounts, and select the next pot account | `IFileRepository<Guid, AccountDataObject>`, `TimeProvider`, `ILogger` | Singleton |
| `DeviceService` | Resolve and persist device links and collecting settings | `IFileRepository<Guid, AccountDataObject>`, `IFileRepository<Guid, DeviceDataObject>`, `ILogger` | Singleton |
| `AccountMappingExtensions` | Translate account records | None | Static |
| `DeviceMappingExtensions` | Translate device records | None | Static |
| `DeviceSettingsMappingExtensions` | Translate device settings records | None | Static |

## 🗂️ Architectural Areas

### API

Paths:
- `HoneyGain.Orchestrator/Api/Controllers`
- `HoneyGain.Orchestrator/Api/Requests`
- `HoneyGain.Orchestrator/Api/Responses`

Responsibilities:
- Expose the HTTP routes and translate requests and responses.
- Authorise requests with the configured API keys.

Boundary rules:
- Controllers depend on service interfaces only, never on data objects or repositories.

### Service

Paths:
- `HoneyGain.Orchestrator/Service`
- `HoneyGain.Orchestrator/Service/Models`
- `HoneyGain.Orchestrator/Service/Mapping`

Responsibilities:
- Enforce domain rules such as account uniqueness and device-existence handling.
- Orchestrate repository reads and writes and log operations.

Boundary rules:
- Services do not depend on ASP.NET Core.
- Domain models do not depend on data objects or the API layer.

### DataAccess

Paths:
- `HoneyGain.Orchestrator/DataAccess/DataObjects`

Responsibilities:
- Represent persisted entities with a GUID identifier.

Boundary rules:
- Data objects do not depend on the API or service layers.

### Settings

Paths:
- `HoneyGain.Orchestrator/Configuration`

Responsibilities:
- Hold the bound security and data store settings.

Boundary rules:
- Settings classes are plain data holders with no behaviour.

### Logging

Paths:
- `HoneyGain.Orchestrator/Logging`

Responsibilities:
- Define the operations and structured log keys used by the services.

Boundary rules:
- Logging types depend only on NuciLog contracts.

## 💾 Data Architecture

```mermaid
flowchart LR
    Request["Request DTO"] --> Service["Service model"]
    Service --> DataObject["Data object"]
    DataObject --> Json["JSON store"]
    Json --> DataObject2["Data object"]
    DataObject2 --> Service2["Service model"]
    Service2 --> Response["Response DTO"]
```

| Data or Store | Owner | Representation and Storage | Lifecycle or Consistency |
|---------------|-------|----------------------------|--------------------------|
| `AccountDataObject` | `AccountService` | GUID identifier, e-mail, password, pot-last-opened timestamp; JSON file | Created through the API; updated in place by NuciDAL on save |
| `DeviceDataObject` | `DeviceService` | GUID identifier, name, account identifier, and a nested settings object (retry interval, collecting network, battery level limit, roaming policy, SSID blacklist); JSON file | Created or updated through the API; a device references exactly one account |
| `DeviceSettingsDataObject` | `DeviceService` | Nested within `DeviceDataObject`; initialised with the default settings so records without settings resolve to them | Updated in place with the owning device |

## 🔌 Interfaces and Integrations

| Interface or Integration | Direction | Contract | Owner | Failure Semantics |
|--------------------------|-----------|----------|-------|-------------------|
| `POST /Accounts` | Inbound | JSON request and response | `AccountsController` | Missing account, duplicates, or invalid input return an error response |
| `GET /Devices/{name}` | Inbound | JSON request and response | `DevicesController` | Unknown device returns a not-found response |
| `POST /Devices` | Inbound | JSON request and response | `DevicesController` | Duplicate device name or unknown account returns an error response |
| `PUT /Devices/{name}/account` | Inbound | JSON request and response | `DevicesController` | Unknown device or account returns a not-found response |
| `PUT /Accounts/{email}/pot-last-opened-at` | Inbound | JSON request and response | `AccountsController` | Unknown account returns a not-found response |
| `GET /Accounts/next-pot` | Inbound | JSON request and response | `AccountsController` | No eligible account returns a not-found response |
| `GET /Devices/{name}/settings` | Inbound | JSON request and response | `DevicesController` | Unknown device returns a not-found response |
| `PUT /Devices/{name}/settings` | Inbound | JSON request and response | `DevicesController` | Unknown device returns a not-found response; invalid settings return a bad-request response |
| NuciDAL JSON repository | Outbound | Local JSON files | `AccountService`, `DeviceService` | Repository exceptions propagate to the exception-handling middleware |

## 🔀 Key Processes

### Create an Account

```mermaid
sequenceDiagram
    participant Admin as Administrator
    participant Controller as AccountsController
    participant Service as AccountService
    participant Repository as Account repository
    Admin->>Controller: POST /Accounts
    Controller->>Controller: Authorise with administrator API key
    Controller->>Service: AddAccount(request)
    Service->>Service: Generate accountId (Guid.NewGuid)
    Service->>Repository: Add and SaveChanges
    Service-->>Controller: Completion
    Controller-->>Admin: Success response
```

The service generates the account identifier server-side (`Guid.NewGuid()`); clients never supply it.

### Read Accounts by Device Name

```mermaid
sequenceDiagram
    participant Collector as Collector client
    participant Controller as DevicesController
    participant Service as DeviceService
    participant DeviceRepo as Device repository
    participant AccountRepo as Account repository
    Collector->>Controller: GET /Devices/{name}
    Controller->>Controller: Authorise with user API key
    Controller->>Service: GetAccountByDevice(name)
    Service->>DeviceRepo: Find by name
    DeviceRepo-->>Service: Device or none
    Service->>AccountRepo: Get(accountId)
    AccountRepo-->>Service: Account
    Service-->>Controller: Response
    Controller-->>Collector: Success response
```

The lookup is case-insensitive by device name and returns a not-found response when no device matches.

### Change the Account Linked to a Device

```mermaid
sequenceDiagram
    participant Admin as Administrator
    participant Controller as DevicesController
    participant Service as DeviceService
    participant AccountRepo as Account repository
    participant DeviceRepo as Device repository
    Admin->>Controller: PUT /Devices/{name}/account
    Controller->>Controller: Authorise with administrator API key
    Controller->>Service: ChangeDeviceAccount(name, request)
    Service->>AccountRepo: Find(account e-mail equalsIgnoreCase)
    AccountRepo-->>Service: Account or none
    Service->>DeviceRepo: Find by name
    DeviceRepo-->>Service: Device or none
    Service->>DeviceRepo: Update and SaveChanges
    Service-->>Controller: Completion
    Controller-->>Admin: Response
```

The link change updates the account of an existing device, so a device is never linked to more than one account. Devices are created separately through `POST /Devices`.

### Update the Pot Last-Opened Timestamp

```mermaid
sequenceDiagram
    participant Collector as Collector client
    participant Controller as AccountsController
    participant Service as AccountService
    participant AccountRepo as Account repository
    Collector->>Controller: PUT /Accounts/{email}/pot-last-opened-at
    Controller->>Controller: Authorise with user API key
    Controller->>Service: UpdatePotLastOpenedAt(email, request)
    Service->>AccountRepo: Find by e-mail
    AccountRepo-->>Service: Account or none
    Service->>AccountRepo: Update and SaveChanges
    Service-->>Controller: Completion
    Controller-->>Collector: Response
```

The pot belongs to the account, so devices linked to that account observe the same timestamp. The timestamp may be cleared by supplying `null` or omitting it.

### Select the Next Account for the Pot

```mermaid
sequenceDiagram
    participant Collector as Collector client
    participant Controller as AccountsController
    participant Service as AccountService
    participant Time as TimeProvider
    participant AccountRepo as Account repository
    Collector->>Controller: GET /Accounts/next-pot
    Controller->>Controller: Authorise with user API key
    Controller->>Service: GetNextPot()
    Service->>Time: GetUtcNow()
    Time-->>Service: Current UTC day
    Service->>AccountRepo: Find (pot last opened before today or never opened)
    AccountRepo-->>Service: Eligible accounts
    Service->>Service: Select one account at random
    Service-->>Controller: Selected account or none
    Controller-->>Collector: Success or not-found response
```

The selection is read-only: accounts whose pot was opened during the current UTC day are excluded, and one of the remaining accounts is chosen at random. When every account had its pot opened today, the service raises `KeyNotFoundException`, which becomes a not-found response. The caller records the opening afterwards through `PUT /Accounts/{email}/pot-last-opened-at`.

### Read and Change Device Settings

```mermaid
sequenceDiagram
    participant Caller as Caller
    participant Controller as DevicesController
    participant Service as DeviceService
    participant DeviceRepo as Device repository
    Caller->>Controller: GET or PUT /Devices/{name}/settings
    Controller->>Controller: Authorise with user or administrator API key
    Controller->>Service: GetDeviceSettings or ChangeDeviceSettings
    Service->>DeviceRepo: Find by name
    DeviceRepo-->>Service: Device or none
    Service->>Service: Apply defaults and validate (on change)
    Service->>DeviceRepo: Update and SaveChanges (on change)
    Service-->>Controller: Settings response or completion
    Controller-->>Caller: Success response
```

Reads use the user API key and changes use the administrator API key. A settings change applies only the supplied settings to an existing device, keeping the stored values of the remaining settings, and rejects invalid values. Settings are bounded by `DeviceSettings.Validate`: the retry interval must be positive, the battery level limit must be between `1` and `100`, and SSID blacklist entries must not be blank.

## 🧵 Cross-Cutting Concerns

### Security and Privacy

Requests are authenticated with API keys supplied through the `Authorization` header, and the Nuci API middleware enforces the mandatory security headers, replay protection, and scanner protection. Account passwords and API keys are never written to logs; only identifiers, device names, and e-mail addresses are logged as structured keys.

### Error Handling

Domain violations such as duplicate accounts and missing devices or accounts throw `ArgumentException` or `KeyNotFoundException`. The Nuci API exception-handling middleware translates these into bad-request and not-found responses, and translates authentication failures into unauthorised responses.

### Observability

Services emit structured logs through NuciLog with an operation and key-value pairs. The request logging middleware records request metadata. Logs are written to the configured file when file output is enabled.

### Configuration

| Configuration Area | Source | Responsibility | Supersede or Secret Policy |
|--------------------|--------|----------------|---------------------------|
| `securitySettings` | JSON, environment, or secret store | API key authentication | Secret values supplied at run time; placeholders in tracked files |
| `dataStoreSettings` | JSON or environment | JSON store paths | Overridden by environment configuration |
| `nuciLoggerSettings` | JSON or environment | Logging output | File output toggled by configuration |

## 🧭 Dependency Direction and Rules

Dependencies point inward from the API toward the service layer and, from there, toward repositories and data objects.

```mermaid
flowchart LR
    Controllers --> Services
    Services --> Repositories
    Services --> Mapping
    Mapping --> DataObjects
    Mapping --> Models
```

The principal dependency rules are:
- Controllers depend on service interfaces only, never on repositories or data objects.
- Data objects do not depend on the API or service layers.
- Domain models do not depend on data objects or the API layer.
- Mapping extensions do not depend on the API layer.

## 📦 External Dependencies

| Dependency | Responsibility | Integration Boundary | Architectural Consequence |
|------------|----------------|----------------------|---------------------------|
| `NuciAPI` | Request and response contracts | API request and response types | Shared contract shape across Nuci APIs |
| `NuciAPI.Controllers` | API key authorisation and controller base | Controllers | Standardised request processing and authorisation |
| `NuciAPI.Middleware.*` | Exception handling, logging, and security | Middleware pipeline | Centralised cross-cutting behaviour |
| `NuciDAL` | JSON-file repositories | Repository interfaces | Local persistence without an external database |
| `NuciLog` | Structured logging | Service logger | Consistent structured log output |

## 🚀 Deployment and Operations

The service is deployed as a self-hosted ASP.NET Core process that persists state in local JSON files.

| Concern | Current Design | Architectural Consequence |
|---------|----------------|---------------------------|
| Process topology | Single ASP.NET Core process | One process owns the JSON stores |
| Persistent state | Account and device JSON files | Backups and restores operate on these files |
| Scaling | Single instance assumed | Multiple instances sharing the same files are not coordinated |
| Startup and shutdown | Generic Host lifecycle | Stores are created when missing during startup |
| Operator-visible outputs | Log file and console output | Operators inspect logs for diagnostics |

## 🛡️ Compatibility Contracts

| Contract | Owner | Invariant | Verification | Change Policy |
|----------|-------|-----------|--------------|---------------|
| Account and device JSON names | API and data objects | Field names used in requests and responses | Integration tests and serialisation conventions | Change requires coordinated client updates |
| API routes | `AccountsController`, `DevicesController` | Method and path combinations | Integration tests | Change requires a documented migration |
| API key authentication | Controllers | API keys are supplied through `Authorization` | Integration tests | Change requires coordinated client updates |

## ✅ Testing and Verification

Verified by three test projects: unit tests for the services, integration tests for the HTTP API, and architecture tests for source, semantic, project, and solution conventions.

Execute the principal automated verification with:

```bash
dotnet test
```

## ⚠️ Design Constraints

- **Single account per device:** A device references exactly one account, enforced by the `AccountId` property and the link-change process.
- **Local JSON persistence:** State is persisted in local files with no external database, so concurrency and scaling are limited to a single instance.
- **Account confidentiality:** Accounts are stored in plain form in local files, so file access must be restricted.
- **API key authentication only:** Requests are authenticated with shared API keys rather than per-user identities.
- **Defaulted device settings:** Unspecified device settings are stored with default values (`10` minutes, `Any`, `50` percent, roaming denied), so a device is always fully configured.

## 🗺️ Source Map

| Area | Path |
|------|------|
| API | `HoneyGain.Orchestrator/Api` |
| Service | `HoneyGain.Orchestrator/Service` |
| DataAccess | `HoneyGain.Orchestrator/DataAccess` |
| Configuration | `HoneyGain.Orchestrator/Configuration` |
| Logging | `HoneyGain.Orchestrator/Logging` |

## 📚 Related Documentation

- [README.md](./README.md) describes usage, configuration, and installation.
- [SECURITY.md](./SECURITY.md) describes vulnerability reporting and supported versions.
- [PRIVACY.md](./PRIVACY.md) describes data handling.
