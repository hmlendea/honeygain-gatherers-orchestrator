# Troubleshooting

## Symptom: `500` on the first request

Check whether the JSON stores exist and are writable; startup creates them when missing. Look at `logfile.log` for the `Failure` entry with the underlying exception instead of relying only on the client-visible message.

## Symptom: `400` — missing header

Requests without `X-Client-ID`, `X-Request-ID`, or `X-Timestamp` are rejected by `UseNuciApiHeaderValidation`.

## Symptom: `409 ALREADY_PROCESSED` or replay rejection

The replay-protection middleware rejects a repeated `(clientId, requestId, path)` triple, or a timestamp older than five minutes. Generate a fresh `X-Request-ID` (uppercase GUID) and current `X-Timestamp` per request.

## Symptom: `401` despite a valid key

`NuciApiAuthorisation.ApiKey` supports a bare key or `Bearer <key>`; confirm the exact key bound from configuration matches the supplied value and that the key belongs to the action (administrator for writes, user for reads).

## Symptom: `404` on `GET /Devices/{deviceName}`

The device name was never created or uses a different case. Device names are compared case-insensitively; names are created implicitly by `PUT /Devices/{deviceName}/account`.

## Symptom: service refuses to start

Blank `administratorApiKey`, `userApiKey`, `accountStorePath`, or `deviceStorePath` abort startup via `ServiceCollectionExtensions.ValidateSettings`. Supply non-placeholder values through configuration.

## Symptom: no logs in `logfile.log`

Check `nuciLoggerSettings:isFileOutputEnabled` and that the process can write to the `logFilePath` directory; console output is always emitted.
