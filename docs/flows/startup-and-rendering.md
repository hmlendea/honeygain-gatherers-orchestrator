# Startup and store initialisation

```mermaid
sequenceDiagram
    participant Host as Generic Host
    participant Program
    participant Startup
    participant SCE as ServiceCollectionExtensions
    participant Store as JSON stores

    Host->>Program: Main(args)
    Program->>Host: Build().Run()
    Host->>Startup: ConfigureServices(services)
    Startup->>SCE: AddConfigurations(configuration)
    SCE->>SCE: Bind SecuritySettings, DataStoreSettings, NuciLoggerSettings
    SCE->>SCE: ValidateSettings (throws on blank key/path)
    Startup->>SCE: AddCustomServices()
    Host->>Startup: Configure(app, env)
    Startup->>Store: CreateStoreIfMissing(accountStorePath)
    Startup->>Store: CreateStoreIfMissing(deviceStorePath)
    Startup->>Host: Compose middleware pipeline
```

## Steps

1. `Program.Main` creates the host via `CreateHostBuilder` and runs it.
2. `Startup.ConfigureServices` adds controllers and registers configuration + services.
3. `HoneygainGatherersOrchestrator.ServiceCollectionExtensions.AddConfigurations` binds and validates settings; any blank API key or store path throws `ArgumentException` during startup.
4. `AddCustomServices` registers the logger, JSON repositories, and the two services as singletons.
5. `Startup.Configure` creates the account and device JSON files with `[]` when missing, then builds the middleware pipeline.

## Failure conditions

- Missing/blank `administratorApiKey`, `userApiKey`, `accountStorePath`, or `deviceStorePath` → startup aborts with `ArgumentException`.
- Directory/file creation failure → exception propagates from `CreateStoreIfMissing`.

## Related

- [components/host-and-composition.md](../components/host-and-composition.md)
- [configuration.md](../configuration.md)
