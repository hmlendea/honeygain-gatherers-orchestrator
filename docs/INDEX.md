# HoneyGain Orchestrator repository documentation

## Repository summary

**Honeygain Orchestrator** is an authenticated ASP.NET Core REST API that stores HoneyGain account credentials (e-mail address plus password) and maintains the association between device names and those accounts. Each account and device is identified by a `Guid`. A device may be linked to only one account, while several devices may share the same account. Each device also carries collecting settings: retry interval, permitted networks, battery level limit, roaming permission, and a Wi-Fi SSID blacklist. State is persisted in local JSON files through NuciDAL, with no external database.

The repository splits code into four projects:

- `HoneyGain.Orchestrator` — ASP.NET Core web application (API controllers, services, configuration, logging, data objects)
- `HoneyGain.Orchestrator.UnitTests` — NUnit service-level tests
- `HoneyGain.Orchestrator.IntegrationTests` — NUnit API integration tests against `Microsoft.AspNetCore.Mvc.Testing`
- `HoneyGain.Orchestrator.ArchitectureTests` — ArchUnit.NET source-file conventions and dependency rules

## Root document map

| Document | Location | Purpose |
|----------|----------|---------|
| Architecture | [ARCHITECTURE.md](./ARCHITECTURE.md) | High-level system architecture |
| Security policy | [SECURITY.md](./SECURITY.md) | Vulnerability reporting and supported versions |
| Privacy | [PRIVACY.md](./PRIVACY.md) | Personal-data handling |
| Roadmap | [ROADMAP.md](./ROADMAP.md) | Planned work |
| Contributing | [CONTRIBUTING.md](./CONTRIBUTING.md) | Contribution guidelines |
| Code of Conduct | [CODE_OF_CONDUCT.md](./CODE_OF_CONDUCT.md) | Conduct standards |
| Licence | [LICENSE](./LICENSE) | GNU General Public License v3.0 |

## Documentation catalogue

| Document | Description |
|----------|-------------|
| [INDEX.md](#) | This master index and navigation page |
| [architecture.md](./architecture.md) | Deep-dive architecture complementing root `ARCHITECTURE.md` |
| [build-and-deployment.md](./build-and-deployment.md) | Build pipeline, release workflows, deployment |
| [change-guide.md](./change-guide.md) | How to safely modify common areas |
| [configuration.md](./configuration.md) | Configuration schema, sources, precedence |
| [concurrency-and-scheduling.md](./concurrency-and-scheduling.md) | Threading and scheduling assumptions |
| [data-model.md](./data-model.md) | Domain entities, relationships, persistence layout |
| [dependencies.md](./dependencies.md) | External NuGet packages and internal dependencies |
| [design-decisions.md](./design-decisions.md) | Recorded architectural decisions and rationale |
| [documentation-maintenance.md](./documentation-maintenance.md) | How to keep docs current |
| [error-handling.md](./error-handling.md) | Error taxonomy and handling patterns |
| [faq.md](./faq.md) | Frequently asked questions |
| [integrations.md](./integrations.md) | NuciLog/NuciAPI/NuciDAL integration |
| [logging.md](./logging.md) | Logging framework, levels, fields, sinks |
| [quick-start.md](./quick-start.md) | Getting started for newcomers |
| [repository-overview.md](./repository-overview.md) | Repository purpose, scope, entry points |
| [repository-structure.md](./repository-structure.md) | Source tree layout |
| [security.md](./security.md) | Security model, threats, mitigations |
| [state-and-persistence.md](./state-and-persistence.md) | JSON stores, retention, operations |
| [testing.md](./testing.md) | Test strategy, organisation, coverage |
| [troubleshooting.md](./troubleshooting.md) | Common issues and resolutions |
| [api-reference/INDEX.md](./api-reference/INDEX.md) | API reference index and endpoint summary |
| [components/](#components) | Per-component deep dives |
| [behaviour/](#behaviour) | User-facing behaviours |
| [flows/](#flows) | End-to-end execution flows |

### Components

| Document | Description |
|----------|-------------|
| [host-and-composition.md](./components/host-and-composition.md) | Program startup, Startup composition root |
| [presentation.md](./components/presentation.md) | API controllers and HTTP contract |
| [application-services.md](./components/application-services.md) | AccountService and DeviceService business logic |
| [integration-models.md](./components/integration-models.md) | Data objects, domain models, mappings |

### Behaviours

| Document | Description |
|----------|-------------|
| TODO | No behaviour docs yet |

### Flows

| Document | Description |
|----------|-------------|
| [startup-and-rendering.md](./flows/startup-and-rendering.md) | Host and store initialisation |
| [create-account.md](./flows/create-account.md) | Account creation flow |
| [get-account-by-device.md](./flows/get-account-by-device.md) | Retrieve account by device name |
| [change-device-account.md](./flows/change-device-account.md) | Device link change flow |
| [update-pot-last-opened-at.md](./flows/update-pot-last-opened-at.md) | Pot last-opened timestamp update flow |
| [get-next-pot.md](./flows/get-next-pot.md) | Next pot account selection flow |
| [get-device-settings.md](./flows/get-device-settings.md) | Retrieve device settings |
| [change-device-settings.md](./flows/change-device-settings.md) | Device settings change flow |

## Navigation aids

- **Start here:** [quick-start.md](./quick-start.md) — clone, configure, build, run, test
- **Deep dive:** [architecture.md](./architecture.md), [components/](#components)
- **Debug:** [flows/](#flows), [troubleshooting.md](./troubleshooting.md), [error-handling.md](./error-handling.md)
- **API:** [api-reference/INDEX.md](./api-reference/INDEX.md)

## Maintenance metadata

| Field | Value |
|-------|-------|
| Last reviewed | 2026-12-11 |
| Owner | hmlendea |
| Coverage | Root documents (`ARCHITECTURE.md`, `SECURITY.md`, `ROADMAP.md`, `PRIVACY.md`, `CONTRIBUTING.md`, `CODE_OF_CONDUCT.md`, `LICENSE`) plus generated `docs/` tree |
