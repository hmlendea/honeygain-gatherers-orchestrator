# Ambiguities and open questions

## Open decisions

1. **Account deletion** — No endpoint deletes accounts or devices. Removal currently requires stopping the service and editing the JSON files.
2. **Multiple accounts per device** — The model enforces one account per device, exactly as requested. Changing this would require a link table instead of `AccountId`.
3. **Referential integrity in storage** — The API validates account existence when linking, but existing JSON files can still contain orphaned references if edited externally.
4. **Concurrent writers** — Two processes sharing the same JSON paths race with whole-file last-writer-wins saves.
5. **Case normalization of device names** — Lookups are case-insensitive but names are stored as supplied on first creation.

## Unresolved TODOs

- None in code (no `TODO` comments in production sources).

## Known gaps

| Gap | Impact | Workaround |
|-----|--------|------------|
| No list/query endpoints | Cannot enumerate accounts or devices via HTTP | Read the JSON files |
| Plain-text passwords | Anyone with file access can read them | Restrict filesystem access/encrypt at rest |
| No rate limiting | Nuci middleware protects against scanners/replays only | Terminate through a reverse proxy with throttling |
