# Change guide

## Add a new endpoint

1. Define the request/response DTOs under `Api/Requests` and `Api/Responses` (keep `JsonPropertyName` and `[Required]` accurate).
2. Add the operation to the service interface and implementation (respect the log-and-rethrow pattern with a new operation/key when appropriate).
3. Add the controller action returning non-generic `ActionResult`, calling `ProcessRequest`.
4. Add unit tests for the service and integration tests for the route.
5. Update [api-reference/INDEX.md](./api-reference/INDEX.md) and the relevant controller page.

## Rename a route or field

- Update the controller `[Route]`/`[HttpX]` attributes, the request/response `JsonPropertyName` values, and every reference in tests.
- The `dataStoreSettings` store paths and repository registrations live in `ServiceCollectionExtensions` and `appsettings.json` — rename there too.

## Modify a data-object field

1. Update `AccountDataObject`/`DeviceDataObject` (and the matching domain model in `Service/Models`).
2. Update the mapping extensions in `Service/Mapping`.
3. Update any service code that reads/writes the field.
4. Existing JSON files are not migrated; operators should recreate them or edits must preserve compatibility.

## Add a middleware

Register in `HoneygainGatherersOrchestrator.Startup.ConfigureServices` (for `Add*`) and `Startup.Configure` (for `Use*`) following the existing pipeline order.

## Change an auth key or store path

Edit `appsettings.json` (or environment variables) and update [configuration.md](./configuration.md).
