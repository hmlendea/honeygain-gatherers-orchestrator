# Privacy and Personal Data

This document describes how Honeygain Gatherers Orchestrator handles personal data when it is deployed and operated, whether by the project maintainers or by a self-hosted operator.

## 📑 Table of Contents

- [What This Document Covers](#what-this-document-covers)
- [Self-Hosted Deployments](#self-hosted-deployments)
- [Data We Handle](#data-we-handle)
  - [Data Provided to the Application](#data-provided-to-the-application)
  - [Data Generated or Collected by the Application](#data-generated-or-collected-by-the-application)
  - [Data Received from Integrations](#data-received-from-integrations)
- [Processing and Use](#processing-and-use)
- [Storage, Retention, and Deletion](#storage-retention-and-deletion)
- [External Processing and Integrations](#external-processing-and-integrations)
- [Data Protection and Security](#data-protection-and-security)
- [Document Changes](#document-changes)
- [Contact](#contact)

## 🔎 What This Document Covers

This document describes how Honeygain Gatherers Orchestrator at https://github.com/hmlendea/honeygain-gatherers-orchestrator manages personal data. It covers the application conduct and verified integrations described below. Where the software is self-hosted, the instance operator may have separate responsibilities described below.

## 🏠 Self-Hosted Deployments

Honeygain Gatherers Orchestrator is designed to be self-hosted. This document describes the data handling performed by the application itself; a self-hosted instance operator controls the instance's configuration, local storage, logs, backups, access controls, preservation, and request handling, because the project does not directly control those functions once the software is deployed.

The application does not send stored accounts, device links, or telemetry to the project maintainers. Any data that leaves a self-hosted instance depends on the operator's hosting, reverse proxy, and monitoring choices.

## 📥 Data We Handle

### Data Provided to the Application

- HoneyGain account e-mail addresses and passwords, supplied by an operator or provisioning tool.
- Device names and the account link assigned to each device.

### Data Generated or Collected by the Application

- Log entries describing requests and operations. Logs are written to the configured log file and disabled by configuration when not required.

### Data Received from Integrations

- The application has no built-in integration that supplies personal data from third parties.

## 🧭 Processing and Use

The application processes the data described above for these verified functions:
- Account storage — account e-mail address and password
- Device linking — device name and the linked account identifier
- Account retrieval by device name — device name and the linked account
- Operational logging — request and operation metadata

## 🗄️ Storage, Retention, and Deletion

Accounts and device links are stored in the JSON files configured through `accountStorePath` and `deviceStorePath`. Log entries are stored in the file configured through `logFilePath`. The application does not expire these files; the operator controls retention, deletion, and backups. A self-hosted operator is responsible for locating, protecting, and deleting these files.

## 🔗 External Processing and Integrations

The application has no built-in external data transfer. Any external processing results from the operator's hosting and monitoring configuration.

| Service or integration | Purpose | Data involved | Configuration or documentation |
|------------------------|---------|---------------|--------------------------------|
| None by default | The application transfers no data externally by default | None | — |

## 🛡️ Data Protection and Security

The application protects data by requiring API key authentication for every request and by relying on the Nuci API security middleware for header validation, replay protection, and scanner protection. Account passwords and API keys are never written to logs. A self-hosted operator is responsible for updates, secret management, file access controls, network exposure, backups, and log protection.

The original maintainers are not responsible for changes, modifications, or privacy issues introduced by downstream forks.

## 🔄 Document Changes

Update this document when application data processes, storage, integrations, or deployment responsibilities change. The current version is published at [PRIVACY.md](https://github.com/hmlendea/honeygain-gatherers-orchestrator/blob/master/PRIVACY.md).

## 📬 Contact

For questions about application data handling, contact the project maintainers. For a self-hosted instance, contact the instance operator, unless the project explicitly manages the request. Include the nature of the request and the affected deployment or data process, if any; do not send passwords, access tokens, or other secrets.
