<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# API design review (alpha)

A review of the SDK's and the module's public surface against the
[.NET Framework Design Guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/), the
[Azure SDK .NET guidelines](https://azure.github.io/azure-sdk/dotnet_introduction.html) and PowerShell's
[cmdlet development guidelines](https://learn.microsoft.com/powershell/scripting/developer/cmdlet/cmdlet-development-guidelines).
The principles it judges by are recorded in [ADR 0009](adr/0009-api-design-principles.md): fluent, type-safe APIs
following the Framework Design Guidelines. The project is alpha, so each fix is made outright, without deprecation. The surface was read from
`PublicAPI.Unshipped.txt` (5,716 entries) and the 208 cmdlets on `main` at 3593ea8.

## What already meets the bar

- One `CancellationToken` last on every async member; `ConfigureAwait(false)`; `TimeProvider` for every clock read.
- Server-side LINQ that refuses what NetBrain cannot filter, and `IAsyncEnumerable<T>` paging that stops when the
  caller stops reading.
- A fluent `NetBrainClientBuilder`, `AddNetBrainClient` with named clients, and `[LoggerMessage]` logging that never
  writes a secret.
- Every mutating cmdlet has `SupportsShouldProcess`; 207 of 208 declare `OutputType`; 81 format views cover the 85
  output types; secrets are `SecureString` or `PSCredential` only.
- The learning path's code is the compiled `samples/` project, pulled in by region.

## Ranked fixes

Ranked by how often a user meets the problem, then by how much it costs to change later.

### SDK

1. **One shape for long-running work.** Twelve methods (`RunAndWaitAsync`, `ExecuteAndWaitAsync`,
   `RunBuildAndWaitAsync`, `WaitAsync`) each repeat `pollInterval` and `timeout`, each copy the same polling loop,
   return different things (a record, a list, a `string`, a tuple), and only some let a caller take up a wait by id.
   Fix: one `NetBrainPollingOptions` (`Interval`, `Timeout`) in the same place on every wait, one internal polling
   loop, a record wherever a tuple was, and a `WaitAsync(id, polling)` on every area whose work has an id. A full
   `Operation<T>` object, as the Azure SDK has, was weighed and left out: NetBrain's start calls already answer ids,
   and a start-then-`WaitAsync` pair reads as plainly in C# and maps one to one onto the cmdlets' `-Wait`.
2. **One naming rule for collections.** Lists are `ListAsync` on 9 clients, `Get{Plural}Async` on about 30 methods and
   `EnumerateAsync` on 6, with the area repeated (`ApiServers.GetApiServersAsync`). Fix: `GetAsync` answers one item,
   `ListAsync` answers a whole small list, `EnumerateAsync` pages lazily, and the area name is never repeated.
3. **One rule for "not there".** Six `GetAsync` methods answer `null`, five lookups throw `NetBrainNotFoundException`
   (a `KeyNotFoundException`), and the server's own refusal is `NetBrainApiException` with `Kind = NotFound`. A caller
   needs three catches to handle every SDK failure. Fix: `GetAsync` answers `null` when NetBrain has no such item;
   every other failure NetBrain or the SDK reports is a `NetBrainApiException` with a `Kind`, including `NotFound`
   and `NotSupported` (today's `NetBrainVersionException`). Transport failures stay the BCL's.
4. **Request records instead of long optional lists.** `Users.GetUsageDetailsAsync` takes six optional parameters,
   `GetUsageReportAsync` and `R11Benchmark.GetResultDevicesAsync` five, and `Devices.DeleteAsync` takes two nullable
   lists, addresses first, of which one must be set. Fix: a query record with `init` properties where a method takes
   four or more options (`NetBrainUsageQuery`, `NetBrainBenchmarkResultQuery`), and hostnames first, both optional,
   on `Devices.DeleteAsync`, so `DeleteAsync(["core1"])` reads as it does everywhere else.
5. **Dependency injection that reads configuration.** `AddNetBrainClient` takes only a builder callback. Fix: an
   overload that binds `NetBrainClientOptions` from an `IConfiguration` section (secrets from user-secrets or a vault),
   and registrations for `INetBrainService` and each family's service interface, resolved once per client. The
   interfaces themselves are step 3 of the coverage plan (`docs/sdk-coverage.md`, PR #5), taken on here.
6. **Builder verbs.** `With*` sets a value, `Use*` plugs in a service; `SkipCertificateCheck` and
   `AllowUnencryptedCredentials` are neither. Fix: `WithCertificateCheck(bool)`-style or a single
   `ConfigureTransport(...)`, decided when 5 lands.

### Module

1. **Wildcards on names.** Ten cmdlets accept wildcards, but `Get-NBDevice`, the command people reach for first, did
   not, so `Get-NBDevice core*` found nothing. Most other `Get-` cmdlets take ids, where a pattern means nothing. Fix:
   `-Hostname` takes patterns, matched without regard to case on what NetBrain lists for the other parameters (NetBrain
   itself matches hostnames exactly); a name parameter of any later `Get-` cmdlet that lists does the same.
2. **Pipeline input where a CSV or an upstream object feeds it.** 50 of 211 commands take no pipeline input. For the
   `Get-` cmdlets that list everything that is right, but the thirteen `New-` cmdlets cannot be fed from
   `Import-Csv`, so `Import-Csv users.csv | New-NBUser` fails. Fix: bind the `New-` cmdlets' plain parameters
   `ValueFromPipelineByPropertyName`, never a secret.
3. **Tab completion for what NetBrain names.** Only `-Connection` completes, on 207 commands. Fix: argument completers
   for tenants, domains, sites, device groups, discovery and benchmark tasks, network settings and roles, cached per
   connection.
4. **Find-NBDevice's paging.** `Find-NBDevice` exposes NetBrain's paging as `-Limit` and `-Index` and writes bare
   strings. Fix: `SupportsPaging` (`-First`, `-Skip`), and names that pipe by value into `Get-NBDevice`
   (the search answers names only, so an object per name would cost a call each). Case sensitivity stays as it is:
   `Get-NBDevice -IgnoreCase` sends NetBrain's `ignoreCase`, which 8.x does not document, so it cannot become the
   default; patterns (1) already match without regard to case.

### Documentation

1. **Run every example.** The samples compile but CI never runs them. Fix: compile them into the SDK tests and run each
   one that takes a service or a client against the fake server, so a learning-path example that stops working fails
   the build. The samples that build a client for `netbrain.example.com` stay compile-only.

## Order of work

SDK 1 to 4 first, in one pull request each, because the cmdlets call them; then the module fixes; then the docs
gate. Each pull request updates the samples, the learning path and `CHANGELOG.md` with the API it changes.
