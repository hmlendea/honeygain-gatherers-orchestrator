# API usage examples

## Create an account

```bash
curl -X POST https://localhost:5001/Accounts \
  -H "Authorization: $ADMIN_KEY" \
  -H "X-Client-ID: admin-cli" \
  -H "X-Request-ID: $(uuidgen | tr 'a-z' 'A-Z')" \
  -H "X-Timestamp: $(date -u +%Y-%m-%dT%H:%M:%S%z)" \
  -H "Content-Type: application/json" \
  -d '{"email":"ilarion.pintilie@nucilandia.ro","password":"P@ssw0rd!"}'
```

## Create a device

```bash
curl -X POST https://localhost:5001/Devices \
  -H "Authorization: $ADMIN_KEY" \
  -H "X-Client-ID: admin-cli" \
  -H "X-Request-ID: $(uuidgen | tr 'a-z' 'A-Z')" \
  -H "X-Timestamp: $(date -u +%Y-%m-%dT%H:%M:%S%z)" \
  -H "Content-Type: application/json" \
  -d '{"name":"collector-alpha","email":"ilarion.pintilie@nucilandia.ro"}'
```

## Link a device

```bash
curl -X PUT https://localhost:5001/Devices/collector-alpha/account \
  -H "Authorization: $ADMIN_KEY" \
  -H "X-Client-ID: admin-cli" \
  -H "X-Request-ID: $(uuidgen | tr 'a-z' 'A-Z')" \
  -H "X-Timestamp: $(date -u +%Y-%m-%dT%H:%M:%S%z)" \
  -H "Content-Type: application/json" \
  -d '{"email":"ilarion.pintilie@nucilandia.ro"}'
```

## Record the pot last-opened timestamp

```bash
curl -X PUT https://localhost:5001/Accounts/ilarion.pintilie@nucilandia.ro/pot-last-opened-at \
  -H "Authorization: $USER_KEY" \
  -H "X-Client-ID: collector-cli" \
  -H "X-Request-ID: $(uuidgen | tr 'a-z' 'A-Z')" \
  -H "X-Timestamp: $(date -u +%Y-%m-%dT%H:%M:%S%z)" \
  -H "Content-Type: application/json" \
  -d '{"potLastOpenedAt":"2023-02-14T00:00:00Z"}'
```

## Retrieve the next account to open the pot for

```bash
curl https://localhost:5001/Accounts/next-pot \
  -H "Authorization: $USER_KEY" \
  -H "X-Client-ID: collector-cli" \
  -H "X-Request-ID: $(uuidgen | tr 'a-z' 'A-Z')" \
  -H "X-Timestamp: $(date -u +%Y-%m-%dT%H:%M:%S%z)"
```

Response:

```json
{
  "accountId": "3f2504e0-4f89-11d3-9a0c-0305e82c3301",
  "email": "ilarion.pintilie@nucilandia.ro",
  "password": "P@ssw0rd!",
  "potLastOpenedAt": "2023-02-14T00:00:00Z"
}
```

Returns `404 NotFound` when every account already had its pot opened today.

## Retrieve the linked account

```bash
curl https://localhost:5001/Devices/collector-alpha \
  -H "Authorization: $USER_KEY" \
  -H "X-Client-ID: collector-cli" \
  -H "X-Request-ID: $(uuidgen | tr 'a-z' 'A-Z')" \
  -H "X-Timestamp: $(date -u +%Y-%m-%dT%H:%M:%S%z)"
```

Response:

```json
{
  "deviceId": "6ba7b810-9dad-11d1-80b4-00c04fd430c8",
  "name": "collector-alpha",
  "accountId": "3f2504e0-4f89-11d3-9a0c-0305e82c3301",
  "email": "ilarion.pintilie@nucilandia.ro",
  "password": "P@ssw0rd!",
  "potLastOpenedAt": "2023-02-14T00:00:00Z"
}
```
