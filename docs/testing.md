# Testing

## Test projects

| Project | Framework | Scope |
|---------|-----------|-------|
| `HoneyGain.Orchestrator.UnitTests` | NUnit + Moq | Service logic with mocked repositories |
| `HoneyGain.Orchestrator.IntegrationTests` | NUnit + `Microsoft.AspNetCore.Mvc.Testing` | HTTP surface against the real host with temporary stores |
| `HoneyGain.Orchestrator.ArchitectureTests` | NUnit + ArchUnitNET + Roslyn | Source conventions and layer dependency rules |

## Unit tests

`AccountServiceTests` (8 tests):

- `GivenANewAccount_WhenAddingAccount_ThenTheAccountIsStoredWithAServerGeneratedIdentifier`
- `GivenAnExistingAccount_WhenUpdatingThePotLastOpenedAt_ThenTheAccountIsUpdated`
- `GivenAMissingAccount_WhenUpdatingThePotLastOpenedAt_ThenAKeyNotFoundExceptionIsThrown`
- `GivenAnAccountWhosePotWasNotOpenedToday_WhenGettingNextPot_ThenTheAccountIsReturned`
- `GivenAnAccountWithANullPotLastOpenedAt_WhenGettingNextPot_ThenTheAccountIsReturned`
- `GivenSomeAccountsOpenedToday_WhenGettingNextPot_ThenAnUnopenedAccountIsReturned`
- `GivenAllAccountsOpenedToday_WhenGettingNextPot_ThenAKeyNotFoundExceptionIsThrown`
- `GivenNoAccounts_WhenGettingNextPot_ThenAKeyNotFoundExceptionIsThrown`

`DeviceServiceTests` (20 tests):

- `GivenAnExistingDevice_WhenGettingAccountsByDevice_ThenTheLinkedAccountsAreReturned`
- `GivenAMissingDevice_WhenGettingAccountsByDevice_ThenAKeyNotFoundExceptionIsThrown`
- `GivenANewDevice_WhenCreatingIt_ThenTheDeviceIsStoredWithAServerGeneratedIdentifier`
- `GivenAnExistingDevice_WhenCreatingIt_ThenAnArgumentExceptionIsThrown`
- `GivenAMissingAccount_WhenCreatingADevice_ThenAKeyNotFoundExceptionIsThrown`
- `GivenAnExistingDevice_WhenChangingDeviceAccountByEmail_ThenTheLinkIsUpdated`
- `GivenAMissingDevice_WhenChangingDeviceAccountByEmail_ThenAKeyNotFoundExceptionIsThrown`
- `GivenAMissingAccount_WhenChangingDeviceAccountByEmail_ThenAKeyNotFoundExceptionIsThrown`
- `GivenANewDeviceWithoutSettings_WhenCreatingIt_ThenTheDefaultSettingsAreStored`
- `GivenANewDeviceWithSettings_WhenCreatingIt_ThenTheProvidedSettingsAreStored`
- `GivenAnExistingDevice_WhenGettingItsSettings_ThenTheStoredSettingsAreReturned`
- `GivenAMissingDevice_WhenGettingItsSettings_ThenAKeyNotFoundExceptionIsThrown`
- `GivenAnExistingDevice_WhenChangingItsSettings_ThenTheStoredSettingsAreUpdated`
- `GivenUnspecifiedSettings_WhenChangingTheSettings_ThenTheExistingSettingsArePreserved`
- `GivenSomeSettings_WhenChangingTheSettings_ThenOnlyTheProvidedSettingsAreUpdated`
- `GivenAMissingDevice_WhenChangingItsSettings_ThenAKeyNotFoundExceptionIsThrown`
- `GivenANonPositiveRetryInterval_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown`
- `GivenABatteryLevelLimitOutsideTheAcceptedRange_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown`
- `GivenAnUnsupportedCollectingNetwork_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown`
- `GivenABlankWifiSsid_WhenChangingTheSettings_ThenAnArgumentExceptionIsThrown`

Unit tests mock `IFileRepository<Guid, TDataObject>` and `ILogger`, so they are deterministic, offline, and platform-independent.

## Integration tests

`ApiTests` (25 tests), each isolates a fresh `HoneyGainOrchestratorFactory` with a temporary data directory:

- `GivenANewAccount_WhenCreatingIt_ThenTheRequestSucceeds`
- `GivenAAccountLinkedToADevice_WhenGettingByName_ThenTheAccountsAreReturned`
- `GivenADeviceLinkedToAAccount_WhenChangingTheLink_ThenTheAccountsReflectTheNewLink`
- `GivenAMissingDevice_WhenGettingByName_ThenTheRequestIsNotFound`
- `GivenAMissingDevice_WhenChangingTheDeviceLink_ThenTheRequestIsNotFound`
- `GivenAMissingAccount_WhenChangingTheDeviceLink_ThenTheRequestIsNotFound`
- `GivenANewDevice_WhenCreatingIt_ThenTheRequestSucceeds`
- `GivenAnExistingDevice_WhenCreatingItAgain_ThenTheRequestIsRejected`
- `GivenAnIncorrectApiKey_WhenCreatingAAccount_ThenTheRequestIsRejected`
- `GivenMissingSecurityHeaders_WhenCreatingAAccount_ThenTheRequestIsRejected`
- `GivenANewDeviceWithoutSettings_WhenGettingItsSettings_ThenTheDefaultSettingsAreReturned`
- `GivenANewDeviceWithSettings_WhenGettingItsSettings_ThenTheProvidedSettingsAreReturned`
- `GivenAnExistingDevice_WhenChangingItsSettings_ThenTheSettingsReflectTheRequest`
- `GivenAMissingDevice_WhenGettingItsSettings_ThenTheRequestIsNotFound`
- `GivenAMissingDevice_WhenChangingItsSettings_ThenTheRequestIsNotFound`
- `GivenTheUserApiKey_WhenChangingTheSettings_ThenTheRequestIsRejected`
- `GivenANonPositiveRetryInterval_WhenChangingTheSettings_ThenTheRequestIsRejected`
- `GivenABatteryLevelLimitOutsideTheAcceptedRange_WhenChangingTheSettings_ThenTheRequestIsRejected`
- `GivenAnUnsupportedCollectingNetwork_WhenChangingTheSettings_ThenTheRequestIsRejected`
- `GivenAnAccount_WhenUpdatingThePotLastOpenedAt_ThenTheTimestampIsReflected`
- `GivenAMissingAccount_WhenUpdatingThePotLastOpenedAt_ThenTheRequestIsNotFound`
- `GivenTheAdministratorApiKey_WhenUpdatingThePotLastOpenedAt_ThenTheRequestIsRejected`
- `GivenAnAccountWhosePotWasNotOpenedToday_WhenGettingTheNextPot_ThenTheAccountIsReturned`
- `GivenAllAccountsHavingTheirPotOpenedToday_WhenGettingTheNextPot_ThenTheRequestIsNotFound`
- `GivenTheAdministratorApiKey_WhenGettingTheNextPot_ThenTheRequestIsRejected`

`HoneyGainOrchestratorFactory` overrides configuration with in-memory settings (`securitySettings`, `dataStoreSettings`, `nuciLoggerSettings`) and a temporary directory, and deletes that directory on dispose. Requests carry `X-Client-ID`, `X-Request-ID`, `X-Timestamp`, and `X-Forwarded-For`.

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
dotnet test HoneyGain.Orchestrator.UnitTests
```

## Coverage

No coverage tool is configured. Test projects set `ExcludeFromCodeCoverage=true`.
