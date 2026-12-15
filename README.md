[![Donate](https://img.shields.io/badge/-%E2%99%A5%20Donate-%23ff69b4)](https://hmlendea.go.ro/fund.html)
[![Build Status](https://github.com/hmlendea/honeygain-orchestrator/actions/workflows/dotnet.yml/badge.svg)](https://github.com/hmlendea/honeygain-orchestrator/actions/workflows/dotnet.yml)
[![Security Scan](https://github.com/hmlendea/honeygain-orchestrator/actions/workflows/security.yml/badge.svg)](https://github.com/hmlendea/honeygain-orchestrator/actions/workflows/security.yml)
[![License](https://img.shields.io/github/license/hmlendea/honeygain-orchestrator)](https://github.com/hmlendea/honeygain-orchestrator/blob/master/LICENSE)

# HoneyGain Orchestrator

HoneyGain Orchestrator is an authenticated ASP.NET Core API that stores HoneyGain accounts and links device names to them. Each account and device is identified by a GUID, a device may only be linked to a single account, and several devices may share the same account. All state is persisted in local JSON files.

## 📑 Table of Contents

- [Capabilities](#capabilities)
- [Use Cases](#use-cases)
- [Usage](#usage)
  - [Endpoint Reference](#endpoint-reference)
- [Installation](#installation)
  - [Manual Installation](#manual-installation)
- [Configuration](#configuration)
  - [Configuration Files](#configuration-files)
  - [Settings](#settings)
  - [Secret Management](#secret-management)
- [Authentication and Authorisation](#authentication-and-authorisation)
- [Privacy and Data](#privacy-and-data)
- [Development](#development)
  - [Requirements](#requirements)
  - [Setup](#setup)
  - [Build](#build)
  - [Run](#run)
  - [Test](#test)
  - [Continuous Integration](#continuous-integration)
  - [Release](#release)
  - [Dependencies](#dependencies)
- [GitHub Actions](#github-actions)
- [Project Structure](#project-structure)
  - [Projects and Packages](#projects-and-packages)
- [Architecture](#architecture)
- [Deployment](#deployment)
  - [Configuration and Secrets](#configuration-and-secrets)
  - [Backup and Restore](#backup-and-restore)
- [Roadmap](#roadmap)
- [Documentation](#documentation)
- [Contributing](#contributing)
- [Code of Conduct](#code-of-conduct)
- [Security](#security)
- [Support](#support)
- [Project Engagement](#project-engagement)
- [License](#license)

## ✨ Capabilities

- Store HoneyGain accounts, each identified by a GUID and consisting of an e-mail address and a password.
- Link device names to accounts through GUID identifiers.
- Retrieve the accounts linked to a device by its name.
- Reassign a device to a different account, or link a previously unknown device to an account.
- Record when the pot of an account was last opened.
- Select the next account to open the pot for, among the accounts whose pot was not opened today.
- Enforce that a device is linked to exactly one account while several devices may share the same account.
- Persist all accounts and device links in configurable local JSON stores without an external database.
- Store per-device collecting settings: retry interval, permitted networks, battery level limit, roaming policy, and Wi-Fi SSID blacklist.

## 🎯 Use Cases

- **Collector fleet management:** Link each physical or virtual device to the HoneyGain accounts it should operate with.
- **Account rotation:** Reassign a device to another account without renaming the device.
- **Read-only clients:** Let authorised collector clients fetch the accounts linked to a named device.
- **Pot tracking:** Record when an account's pot was last opened so scheduling can avoid opening it again too soon.
- **Pot rotation:** Retrieve a random account whose pot was not opened today, so each account is served once per day.

## 🚀 Usage

Configure the service as described in [Configuration](#configuration), then start it from the repository root:

```bash
dotnet run --project HoneyGain.Orchestrator/HoneyGain.Orchestrator.csproj
```

Use the HTTP or HTTPS URL emitted by ASP.NET Core. All request and response bodies use JSON, and every client must supply the applicable API key and the mandatory security headers.

### Endpoint Reference

| Method | Route | Authorisation | Purpose |
|--------|-------|---------------|---------|
| `POST` | `/Accounts` | Administrator API key | Create an account |
| `POST` | `/Devices` | Administrator API key | Create a device |
| `GET` | `/Devices/{name}` | User API key | Retrieve the account linked to a device |
| `PUT` | `/Devices/{name}/account` | Administrator API key | Change the account linked to a device |
| `PUT` | `/Accounts/{email}/pot-last-opened-at` | User API key | Record when the pot of an account was last opened |
| `GET` | `/Accounts/next-pot` | User API key | Select the next account whose pot should be opened |
| `GET` | `/Devices/{name}/settings` | User API key | Retrieve the collecting settings of a device |
| `PUT` | `/Devices/{name}/settings` | Administrator API key | Change the collecting settings of a device |

The `POST /Devices` route creates a device, while the `PUT` routes update the link or the collecting settings of an existing device and the pot last-opened timestamp of an existing account.

## 📦 Installation

[![Obtain it from GitHub](https://raw.githubusercontent.com/hmlendea/readme-assets/master/badges/stores/github.png)](https://github.com/hmlendea/honeygain-orchestrator/releases)

### Manual Installation

Download the archive for the target runtime from the latest GitHub release and extract it to the desired location. Each archive contains the published application together with its dependencies.

## ⚙️ Configuration

The application is configured through `HoneyGain.Orchestrator/appsettings.json` and the standard ASP.NET Core configuration providers.

### Configuration Files

| File | Scope | Purpose |
|------|-------|---------|
| `HoneyGain.Orchestrator/appsettings.json` | Application | API keys, JSON store paths, and logging |

### Settings

The subsequent settings are recognised:
| Section | Key | Type | Default | Required | Description |
|---------|-----|------|---------|----------|-------------|
| `securitySettings` | `administratorApiKey` | `string` | `—` | Yes | API key required for state-changing account creation and device link changes |
| `securitySettings` | `userApiKey` | `string` | `—` | Yes | API key required for reading accounts by device name |
| `dataStoreSettings` | `accountStorePath` | `string` | `Data/accounts.json` | Yes | Path to the accounts JSON store |
| `dataStoreSettings` | `deviceStorePath` | `string` | `Data/devices.json` | Yes | Path to the devices JSON store |
| `nuciLoggerSettings` | `logFilePath` | `string` | `logfile.log` | No | Path to the log file |
| `nuciLoggerSettings` | `isFileOutputEnabled` | `bool` | `true` | No | Whether log entries are written to a file |

### Secret Management

The `administratorApiKey` and `userApiKey` values are secret references. In the tracked configuration they are placeholders, and the effective values are supplied at run time through environment variables, user secrets, or a secret store. Never commit real API keys.

## 🔐 Authentication and Authorisation

Every request must be authorised with an API key supplied through the `Authorization` header. Two keys are recognised: an administrator key for state-changing operations and a user key for read operations. Requests must also carry the security headers required by the Nuci API middleware, namely `X-Client-ID`, `X-Request-ID`, and `X-Timestamp`.

| Role or Scope | Access | Intended Audience |
|---------------|--------|-------------------|
| Administrator API key | Create accounts and change device links | Operators and provisioning tools |
| User API key | Read the accounts linked to a device | Collector clients |

## 🛡️ Privacy and Data

HoneyGain Orchestrator stores the HoneyGain accounts and device links that operators provide, and persists them in local JSON files.

For the detailed description of how the application handles privacy and personal data, see the [Privacy Statement](./PRIVACY.md).

| Data | Purpose | Storage | Retention | Optional |
|------|---------|---------|-----------|----------|
| Account e-mail address and password | Authenticate collectors against HoneyGain | Local JSON store | Until deleted by the operator | No |
| Device name and account link | Resolve which accounts a device must use | Local JSON store | Until deleted by the operator | No |
| Device collecting settings | Control when and over which networks the device collects | Local JSON store | Until deleted by the operator | No |

## 🛠️ Development

### Requirements

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Setup

```bash
git clone https://github.com/hmlendea/honeygain-orchestrator.git
cd honeygain-orchestrator
dotnet restore
```

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run --project HoneyGain.Orchestrator/HoneyGain.Orchestrator.csproj
```

### Test

```bash
dotnet test
```

### Continuous Integration

The `.NET` workflow restores, builds, and tests the solution on every push and pull request. Run `dotnet build` and `dotnet test` locally to reproduce its checks.

### Release

The repository is released through the GitHub Release workflow, which publishes self-contained archives for each supported runtime.

### Dependencies

| Package | Version | Scope | Purpose |
|---------|---------|-------|---------|
| `NuciAPI` | `3.5.1` | Runtime | Nuci API request and response contracts |
| `NuciAPI.Controllers` | `2.3.1` | Runtime | API key authorisation and controller base |
| `NuciAPI.Middleware` | `2.0.2` | Runtime | Shared Nuci API middleware |
| `NuciAPI.Middleware.ExceptionHandling` | `1.0.1` | Runtime | Exception translation middleware |
| `NuciAPI.Middleware.Logging` | `1.0.1` | Runtime | Request logging middleware |
| `NuciAPI.Middleware.Security` | `1.0.5` | Runtime | Scanner protection and header validation |
| `NuciDAL` | `4.0.0` | Runtime | JSON-file repositories |
| `NuciExtensions` | `6.0.1` | Runtime | Shared extension methods |
| `NuciLog` | `1.2.1` | Runtime | Structured logging |
| `NuciLog.Core` | `3.1.0` | Runtime | Logging contracts |

## ⚙️ GitHub Actions

| Workflow | Purpose | What it does |
|----------|---------|--------------|
| [ .NET ](https://github.com/hmlendea/honeygain-orchestrator/blob/master/.github/workflows/dotnet.yml) | Continuous integration | Restores, builds, and tests the solution on pushes and pull requests |
| [ GitHub Release ](https://github.com/hmlendea/honeygain-orchestrator/blob/master/.github/workflows/github-release.yml) | Release publishing | Builds self-contained archives and publishes them as release assets |
| [ Security ](https://github.com/hmlendea/honeygain-orchestrator/blob/master/.github/workflows/security.yml) | Security scanning | Checks for vulnerable packages and runs CodeQL analysis |

## 🗂️ Project Structure

### Projects and Packages

| Project | Type | Purpose |
|---------|------|---------|
| `HoneyGain.Orchestrator` | ASP.NET Core web application | REST API, services, persistence, and configuration |
| `HoneyGain.Orchestrator.UnitTests` | NUnit test project | Service-level unit tests |
| `HoneyGain.Orchestrator.IntegrationTests` | NUnit test project | API integration tests |
| `HoneyGain.Orchestrator.ArchitectureTests` | NUnit test project | Architecture and convention tests |

## 🏗️ Architecture

HoneyGain.Orchestrator separates the HTTP contract, the application services, and the JSON-file persistence layer, with mapping extensions translating between data objects and domain models and each device record carrying its collecting settings.

See the [Architecture Documentation](./ARCHITECTURE.md) for the system context, principal components, runtime processes, ownership boundaries, dependencies, constraints, and extension points.

## 🚢 Deployment

The application is deployed as a self-hosted ASP.NET Core service. Publish it for the target runtime, configure the API keys and store paths, then run the resulting executable behind a reverse proxy.

### Configuration and Secrets

Deployment requires the `administratorApiKey` and `userApiKey` values to be provided through environment variables, user secrets, or a secret store. Document only the key names; never store the values in tracked files.

### Backup and Restore

The service state resides in the account and device JSON stores. Back up these files to preserve the stored accounts and device links, and restore them to recover the service.

## 🗺️ Roadmap

See [ROADMAP.md](./ROADMAP.md) for planned work and forthcoming changes.

## 📚 Documentation

The `docs/` directory contains the detailed repository documentation, including the API reference, component deep dives, execution flows, and operational guides.

| Resource | Description |
|----------|-------------|
| [Documentation Index](./docs/INDEX.md) | Master index and navigation for the `docs/` tree |
| [API Reference](./docs/api-reference/INDEX.md) | Endpoint reference for every controller |
| [Quick Start](./docs/quick-start.md) | Clone, configure, build, run, and test in minutes |
| [Architecture](./docs/architecture.md) | Architectural deep dive complementing `ARCHITECTURE.md` |

## 🤝 Contributing

You are welcome to submit any suggestion, feedback, or modification to this project.

When doing so, please:
- Maintain cross-platform compatibility
- Preserve the existing public contract unless a breaking change is intentional
- Submit focused pull requests that conform to the existing code style
- Maintain your branch synchronised with `master`
- Revise the documentation when functionality changes
- Properly test all modifications, including edge cases and error conditions
- Include tests for additional or modified functionality
- Raise a new [issue](https://github.com/hmlendea/honeygain-orchestrator/issues) for problems or suggestions

See the [Contributing Guidelines](./CONTRIBUTING.md) for details on how to report issues, suggest enhancements, and submit changes.

## 📜 Code of Conduct

See the [Code of Conduct](./CODE_OF_CONDUCT.md) for the standards of conduct expected in all project spaces.

## 🔒 Security

HoneyGain.Orchestrator stores accounts and API keys, so the confidentiality of its configuration and stores is essential.

For information on reporting security vulnerabilities, see the [Security Policy](./SECURITY.md).

## 💬 Support

For support, please [open an issue](https://github.com/hmlendea/honeygain-orchestrator/issues).

## 💝 Project Engagement

Discovered a problem with HoneyGain.Orchestrator or have a suggestion for it? [Open an issue](https://github.com/hmlendea/honeygain-orchestrator/issues)!

If you find this project useful, consider [funding it](https://hmlendea.go.ro/fund.html) or starring ⭐️ it on GitHub!

[![Donate](https://raw.githubusercontent.com/hmlendea/readme-assets/master/donate_generic.png)](https://hmlendea.go.ro/fund.html)

## 📄 License

This project is being distributed under the `GNU General Public License v3.0`.
See [LICENSE](./LICENSE) for additional information.
