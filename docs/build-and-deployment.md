# Build and deployment

## Build

```bash
dotnet build
```

Target framework: `net10.0`. Implicit usings are disabled (`<ImplicitUsings>disable`), nullable reference types are enabled, and every source file declares its own usings.

## Test

```bash
dotnet test
```

## Workflows

| Workflow | File | Triggers | Purpose |
|----------|------|----------|---------|
| .NET | `dotnet.yml` | push to `master`, pull requests | Restore, build, test |
| GitHub Release | `github-release.yml` | published release | Self-contained publish per runtime, attach assets |
| Security | `security.yml` | push/PR (master), weekly schedule | `dotnet list package --vulnerable`, CodeQL |

Each workflow derives the .NET version from `HoneygainGatherersOrchestrator/HoneygainGatherersOrchestrator.csproj`.

## Deployment topology

Single ASP.NET Core process, HTTPS listener, and the two JSON stores on the same filesystem. Deploy by publishing:

```bash
dotnet publish HoneygainGatherersOrchestrator/HoneygainGatherersOrchestrator.csproj -c Release
```

## Environments

`ASPNETCORE_ENVIRONMENT` controls the developer exception page (only in `Development`) and `appsettings.{Environment}.json` selection. Integration tests use environment `IntegrationTests` with in-memory configuration and temp store paths.
