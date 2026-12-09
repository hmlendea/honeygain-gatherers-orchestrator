# Concurrency and scheduling

## Threading model

Nothing in the application schedules work: there are no hosted services, timers, background tasks, or queues. The only asynchronous execution is ASP.NET Core request handling.

## Shared state

| Shared object | Lifetime | Concurrency |
|---------------|----------|-------------|
| `JsonRepository<Guid, AccountDataObject>` | Singleton | NuciDAL: whole-file save on `SaveChanges()` |
| `JsonRepository<Guid, DeviceDataObject>` | Singleton | NuciDAL: whole-file save on `SaveChanges()` |

Services are singletons and stateless beyond their injected repositories.

## Concurrency implications

- Concurrent requests can interleave repository operations. NuciDAL performs a last-writer-wins whole-file save, so higher-level invariants (for example "duplicate account rejected") are enforced sequentially within a request but against concurrent writers.
- The service assumes a single process accessing the JSON files. Multiple processes sharing a path are not coordinated.

## Cancellation

`ProcessRequest` does not thread a `CancellationToken` from the HTTP context into service calls; services complete synchronously.

## Related

- [state-and-persistence.md](./state-and-persistence.md)
- [design-decisions.md](./design-decisions.md)
