# Testing

## Test projects

| Project | Framework | Scope |
|---------|-----------|-------|
| `HoneygainGatherersOrchestrator.UnitTests` | NUnit + Moq | Service logic with mocked repositories |
| `HoneygainGatherersOrchestrator.IntegrationTests` | NUnit + `Microsoft.AspNetCore.Mvc.Testing` | HTTP surface against the real host with temporary stores |
| `HoneygainGatherersOrchestrator.ArchitectureTests` | NUnit + ArchUnitNET + Roslyn | Source conventions and layer dependency rules |

## Unit tests

`AccountServiceTests` (2 tests):

- `GivenANewAccount_WhenAddingAccount_ThenTheAccountIsStored`
- `GivenAnExistingAccount_WhenAddingAccount_ThenAnArgumentExceptionIsThrown`

`DeviceServiceTests` (6 tests):

- `GivenAnExistingDevice_WhenGettingAccountsByDevice_ThenTheLinkedAccountsAreReturned`
- `GivenAMissingDevice_WhenGettingAccountsByDevice_ThenAKeyNotFoundExceptionIsThrown`
- `GivenAnExistingDevice_WhenChangingDeviceAccount_ThenTheLinkIsUpdated`
- `GivenAMissingDevice_WhenChangingDeviceAccount_ThenANewLinkIsCreated`
- `GivenAMissingAccount_WhenChangingDeviceAccount_ThenAKeyNotFoundExceptionIsThrown`
- `GivenAMissingDeviceAndAccount_WhenChangingDeviceAccount_ThenNothingIsCreated`

Unit tests mock `IFileRepository<Guid, TDataObject>` and `ILogger`, so they are deterministic, offline, and platform-independent.

## Integration tests

`ApiTests` (7 tests), each isolates a fresh `HoneygainGatherersOrchestratorFactory` with a temporary data directory:

- `GivenANewAccount_WhenCreatingIt_ThenTheRequestSucceeds`
- `GivenAAccountLinkedToADevice_WhenGettingByDeviceName_ThenTheAccountsAreReturned`
- `GivenADeviceLinkedToAAccount_WhenChangingTheLink_ThenTheAccountsReflectTheNewLink`
- `GivenAMissingDevice_WhenGettingByDeviceName_ThenTheRequestIsNotFound`
- `GivenAMissingAccount_WhenChangingTheDeviceLink_ThenTheRequestIsNotFound`
- `GivenAnIncorrectApiKey_WhenCreatingAAccount_ThenTheRequestIsRejected`
- `GivenMissingSecurityHeaders_WhenCreatingAAccount_ThenTheRequestIsRejected`

`HoneygainGatherersOrchestratorFactory` overrides configuration with in-memory settings (`securitySettings`, `dataStoreSettings`, `nuciLoggerSettings`) and a temporary directory, and deletes that directory on dispose. Requests carry `X-Client-ID`, `X-Request-ID`, `X-Timestamp`, and `X-Forwarded-For`.

## Architecture tests

| Fixture | Checks |
|---------|--------|
| `ArchitectureFitnessTests` | Namespace layer presence, forbidden dependencies (controllers→entities, models→NuciDAL, etc.), controllers depend on interfaces only |
| `ProjectConventionTests` | Build properties, alphabetical packages, no `InternalsVisibleTo`, `.slnx` project inventory |
| `SemanticConventionTests` | Public sealed models, `DataObject` suffix, interface mirroring, controller `ActionResult`/binding, date format provider |
| `SourceFileConventionTests` | One type per file, block namespaces, explicit accessibility, expression bodies, using ordering, layout, no `init` accessors |
| `TestSourceConventionTests` | Fixture naming, Given/When/Then names, parameterised tests, no nested dummies, cached serializer options |

## Running

```bash
dotnet test
```

Or a single project:

```bash
dotnet test HoneygainGatherersOrchestrator.UnitTests
```

## Coverage

No coverage tool is configured. Test projects set `ExcludeFromCodeCoverage=true`.
