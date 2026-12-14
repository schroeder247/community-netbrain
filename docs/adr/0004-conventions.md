<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 0004. Conventions

- **Status:** Accepted
- **Date:** 2026-12-11

## Decision

1. **Async.** Every async member takes an optional `CancellationToken` last, on every overload (RS0026 and RS0027 are
   suppressed for that reason), and awaits with `ConfigureAwait(false)`. Nothing blocks on a task except the module's
   pipeline drain and its synchronous dispose paths, each with its reason beside it.
2. **Time.** Clock reads, delays and timeouts go through the injected `TimeProvider`.
3. **Logging.** `[LoggerMessage]` only, event ids 1000–1999 for the SDK; endpoints are logged by template, and no
   token, password, secret or body ever is. The module routes the SDK's records to Verbose, Debug and Warning.
4. **JSON.** Source-generated only (the SDK is trim- and AOT-safe); replies are read case-insensitively and keep the
   fields no type names (`AdditionalProperties`).
5. **Errors.** NetBrain's refusals, answered with HTTP 200 or an HTTP error (the relation is undocumented), are `NetBrainApiException` with the status code
   and a `Kind`; unreachable servers stay the BCL's exceptions; a call a family lacks is the same exception with `Kind` `NotSupported`, and a name that matches nothing has `Kind` `NotFound` (amended 2026-12-14: these were `NetBrainVersionException` and `NetBrainNotFoundException`).
6. **Mockability.** Clients and services have protected constructors and virtual members.
7. **LINQ.** A condition is translated to what NetBrain filters by, or refused; nothing is fetched to be filtered locally.

## Amendments

- **2026-12-11, to 4 (JSON).** A record read from a reply writes an init-only property with a non-null default as
  `{ get; init => field = value ?? <default>; } = <default>;`. On .NET 10 the JSON source generator sets every
  init-only property a reply leaves out to null, overwriting its initializer (.NET 11 leaves it alone), so a
  non-nullable `string` or list would otherwise read as null there. `ReplyDefaultTests` holds this on both targets.

- **2026-12-12, to 3 (Logging).** The SDK's event ids run from 1000 to 2999: the file, report and R13 areas took 2000
  onward once 1000 to 1999 were spoken for. `docs/reference/log-events.md` lists every one, and `LogEventTests` keeps
  it complete.

- **2026-12-14, naming and waits.** A member that reads one item is `GetAsync` (or `Get{Thing}Async`); one that
  answers a whole collection's members is `ListAsync` (or `List{Things}Async`), and one that pages lazily is
  `EnumerateAsync` (or `Enumerate{Things}Async`). A member keeps `Get` when it reads one document that happens to be
  list-shaped: a run's results, a log, a report, an overview. The area's name is never repeated
  (`ApiServers.ListAsync`, not `ApiServers.GetApiServersAsync`). Every long-running wait takes a
  `NetBrainPollingOptions` after its own arguments and before the token, and an area whose work has an id has
  `WaitAsync(id, polling)` beside its `RunAndWaitAsync`. [api-design-review.md](../api-design-review.md) has the why.
