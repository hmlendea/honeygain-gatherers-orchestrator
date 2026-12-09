# Dependencies

## NuGet packages (runtime)

| Package | Version | Purpose |
|---------|---------|---------|
| `NuciAPI` | 3.5.1 | Request/response base contracts |
| `NuciAPI.Controllers` | 2.3.1 | Controller authorisation (`NuciApiController`, `NuciApiAuthorisation`) |
| `NuciAPI.Middleware` | 2.0.2 | Shared middleware types |
| `NuciAPI.Middleware.ExceptionHandling` | 1.0.1 | Exception → error-response middleware |
| `NuciAPI.Middleware.Logging` | 1.0.1 | Request-logging middleware |
| `NuciAPI.Middleware.Security` | 1.0.5 | Header validation, replay protection, scanner protection |
| `NuciDAL` | 4.0.0 | JSON repositories (`IFileRepository<Guid, TDataObject>`) |
| `NuciExtensions` | 6.0.1 | Extension helpers |
| `NuciLog` | 1.2.1 | Logger implementation (`NuciLogger`) |
| `NuciLog.Core` | 3.1.0 | Logging contracts (`ILogger`, `Operation`, `LogInfoKey`, `OperationStatus`) |

Nuci packages are owned by `hmlendea`; the `csharp-nuget-usage` documentation procedure applies when investigating their behaviour (read version-pinned GitHub documentation instead of decompiling assemblies).

## Test packages

| Project | Packages |
|---------|----------|
| `HoneygainGatherersOrchestrator.UnitTests` | NUnit, Moq, Microsoft.NET.Test.Sdk, NUnit.Analyzers |
| `HoneygainGatherersOrchestrator.IntegrationTests` | NUnit, Microsoft.AspNetCore.Mvc.Testing, … |
| `HoneygainGatherersOrchestrator.ArchitectureTests` | NUnit, TngTech.ArchUnitNET, Microsoft.CodeAnalysis.CSharp |

## Internal projects

```
HoneygainGatherersOrchestrator
  ↑ referenced by
  ├── HoneygainGatherersOrchestrator.UnitTests
  ├── HoneygainGatherersOrchestrator.IntegrationTests
  └── HoneygainGatherersOrchestrator.ArchitectureTests
```

No other projects are referenced. `HoneygainGatherersOrchestrator.slnx` lists the main project first, then the test projects alphabetically.
