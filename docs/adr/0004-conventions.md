<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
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
   and a `Kind`; unreachable servers stay the BCL's exceptions; a call a family lacks is `NetBrainVersionException`.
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

- **2026-12-14, by [0009](0009-typed-bcl-fluent-api.md).** A public record is nominal, never positional: `required`
  for what a request must carry, nullable for what a reply may leave out. A value with a BCL type has it (`IPAddress`,
  `PhysicalAddress`, `IPNetwork`, `DateTimeOffset`, `DateOnly`, `TimeSpan`), read leniently from every documented
  form; a site path is a `NetBrainSitePath`. To 7 (LINQ): the device filter stays the one lambda over a query; other
  queries get short overloads for their main scenario, not lambdas.

