# Presentation

## Routes and controllers

| Endpoint | Controller | Action | Auth | Body |
|----------|------------|--------|------|------|
| `POST /Accounts` | `AccountsController.Post` | `AddAccount` | Administrator key | `AddAccountRequest` |
| `POST /Devices` | `DevicesController.Post` | `CreateDevice` | Administrator key | `CreateDeviceRequest` |
| `GET /Devices/{name}` | `DevicesController.Get` | `GetAccountByDevice` | User key | — |
| `PUT /Devices/{name}/account` | `DevicesController.PutAccount` | `ChangeDeviceAccount` | Administrator key | `ChangeDeviceAccountRequest` |
| `PUT /Accounts/{email}/pot-last-opened-at` | `AccountsController.PutPotLastOpenedAt` | `UpdatePotLastOpenedAt` | User key | `UpdatePotLastOpenedAtRequest` |
| `GET /Accounts/next-pot` | `AccountsController.GetNextPot` | `GetNextPot` | User key | — |
| `GET /Devices/{name}/settings` | `DevicesController.GetSettings` | `GetDeviceSettings` | User key | — |
| `PUT /Devices/{name}/settings` | `DevicesController.PutSettings` | `ChangeDeviceSettings` | Administrator key | `DeviceSettingsRequest` |

## Request binding

Controller actions bind inputs with `NuciAPI.Controllers` attributes (`FromBody`, `FromRoute`). The controllers do not read `HttpContext.Request` directly.

Routing uses `[Route("[controller]")]`, so path segments are `Accounts` and `Devices` — not `/accounts` plural synonyms and no `/api/` prefix.

## Responses

Successful creation and device-link operations return `200 OK` with `NuciApiSuccessResponse.Default` (JSON `{"success":true,"message":"Operation completed successfully.","code":"SUCCESS"}`).

Successful retrieval returns `200 OK` with `GetAccountByDeviceResponse` containing the device and account fields, `GetDeviceSettingsResponse` containing the device settings, or `GetNextPotResponse` containing the selected account fields.

Error statuses are produced by `NuciAPI.Middleware.ExceptionHandling` as `NuciApiErrorResponse` bodies (`success=false`, `message`, `code`, `hmac` null).

## Header requirements

Every request must carry:

| Header | Required | Notes |
|--------|----------|-------|
| `Authorization` | Yes | Nuci API key via `NuciApiAuthorisation.ApiKey(key)` |
| `X-Client-ID` | Yes | `NuciApiHeaderValidation` rejects missing/short values |
| `X-Request-ID` | Yes | Must parse as `Guid`, uppercase |
| `X-Timestamp` | Yes | Must parse as `DateTimeOffset`, within five minutes |
| `X-HMAC` | Optional | Echoed by logging; validated by replay protection |
