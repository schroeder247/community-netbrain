<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 0009. API design principles

- **Status:** Accepted
- **Date:** 2026-12-14

## Context

No single word names the style this SDK aims for, but each part of it has an established name, and "ergonomics" covers
the goal: the easy way to call NetBrain should be the right way. Reviews ([the API design review](../api-design-review.md))
and new areas need one shared vocabulary to judge a design against.

## Decision

The SDK's public API is **fluent and type-safe, and follows the Framework Design Guidelines**. That label is made of
five parts.

1. **Fluent API (an internal DSL).** Chained, typed calls that read like the domain, in the way
   `Where(...).OrderBy(...).Take(...)` does. Here: `new NetBrainDeviceQuery().WithManagementIp(...).IgnoringCase()`, and
   `NetBrainClient.CreateBuilder().WithEndpoint(...).WithClientSecret(...).Build()`. Each step returns a new immutable
   value or the builder, so a chain can be stored, shared and extended.
2. **Set-based (bulk) operations.** An action that applies to whatever a query selects, as in
   `Where(...).DeleteAsync()`. EF Core calls the same idea `ExecuteDelete` and `ExecuteUpdate`. Where NetBrain takes a
   list in one call, the SDK sends it as one call (`Devices.DeleteAsync(hostnames)`); where a query selects the items,
   a bulk method takes the query rather than making the caller loop.
3. **Type-safe query builders ("make illegal states unrepresentable").** What the server cannot do does not compile,
   or is refused before anything is sent. A LINQ condition on `Devices.EnumerateAsync(d => ...)` is translated to what
   NetBrain filters by or refused, never fetched and filtered locally; a release family is a type
   (`GetServiceAsync<NetBrainR12Service>()`); a call the server's release lacks is refused with `Kind` `NotSupported`.
   Prefer an enum, a record or a distinct type to a string or a bool that only some values make sense for.
4. **Extension methods.** The C# mechanism that adds conveniences without changing the client classes
   (`AddNetBrainClient` on `IServiceCollection`). It is how the API is built, not what it is called: use one where the
   receiver is not ours or the method composes existing members, and keep members that need the client's internals on
   the client.
5. **BCL-aligned.** The [.NET Framework Design Guidelines](https://learn.microsoft.com/dotnet/standard/design-guidelines/),
   the conventions behind the base class library: the `Async` suffix and a `CancellationToken` last,
   `IReadOnlyList<T>` and `IAsyncEnumerable<T>` for results, `Try…` pairs, `Get`/`List`/`Enumerate` by what comes back
   ([ADR 0004](0004-conventions.md)), one exception type with a `Kind`, and the "pit of success": the shortest call is
   the safe one (certificate checks on, release checks on, secrets never logged).

The PowerShell module follows the same idea in PowerShell's terms: the
[cmdlet development guidelines](https://learn.microsoft.com/powershell/scripting/developer/cmdlet/strongly-encouraged-development-guidelines),
approved verbs, wildcards on names, pipeline input by value and by property name, and `-First`/`-Skip` paging.

## Consequences

- A new area or a review is judged against these five parts; a deviation is named and justified in its pull request.
- The API design review ranks its fixes by them.
- Breaking changes that move the API toward them are welcome until the first stable release.
