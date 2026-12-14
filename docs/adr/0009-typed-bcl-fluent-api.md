<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# 0009. The public API is typed, built on the BCL, and fluent

- **Status:** Accepted
- **Date:** 2026-12-14
- **Amends:** [0004](0004-conventions.md) (what a public record and a value look like), [0005](0005-sessions.md) (who owns
  a client made by dependency injection)

## Context

The maintainer's other .NET SDKs, community-zabbix and fathom, were compared with this one for their C# shapes: fluent
builders, LINQ and the BCL. Each repository keeps its own rules, and the shapes here are taken only where they fit
NetBrain. An inventory of the 0.1.0-alpha.1 public surface (361 types, 5,718 public API lines) found:

- **Text where .NET has a type.** 35 addresses are `string`: management IPs, gateways, front servers, session
  addresses. MAC addresses and LAN segments are `string`, interface addresses are `"10.8.3.2/30"` strings, about a dozen
  moments are `string` (`"1/25/2019 2:31:35 PM"`), durations are `int` seconds or `"9h 40m 34s"`, and a site path
  (`"My Network/HQ"`) is a `string` everywhere it appears.
- **Positional records.** 91 of the 225 public records are positional. Each parameter is a property, a constructor
  parameter and a `Deconstruct` position, so none of them can gain a field without breaking a caller.
- **One concrete builder.** `NetBrainClientBuilder` has no interface. `AddNetBrainClient` takes an
  `Action<NetBrainClientBuilder>` and builds a private container per client, so a client made by dependency injection
  doesn't use the application's `IHttpClientFactory`, metrics or options. The options can't be read from
  configuration, and their rules live in a private method.
- **No handle on one object.** A device, a discovery task, a tenant or a role is reached by passing its key to every
  call: `Devices.GetConfigurationAsync("core1")`, `Discovery.GetStatusAsync("Nightly")`, ten methods in a row.
- **Only a throwing read.** A read by key throws `NetBrainNotFoundException` when nothing matches, and there is no
  read that returns nothing instead.
- **Tracing, not metrics.** The SDK has an `ActivitySource` but no `Meter`, and no health check.

What already fits stays: the fluent client builder and its verbs, `IAsyncEnumerable<T>` for every paged read, the
device filter that compiles a lambda into NetBrain's own filter and refuses what NetBrain can't filter, `TimeProvider`,
`[LoggerMessage]`, source-generated JSON, and one service per release family ([0002](0002-version-services.md)).

NetBrain's documentation writes the same kind of value in several forms, and no real server has run these tests yet:

| Value | Forms in the docs | Cited at |
| --- | --- | --- |
| A moment | `"1/25/2019 2:31:35 PM"` (no zone), `"2024-03-14T21:04:26.911Z"`, `"1/2/3000,12:00:00 AM"` | R12/User Management/Get Users API.md:258, R12.3a/Topology Management/Get One IP Table API.md:114, R12/Discovery Task Management/Get All Discovery Tasks API.md:83 |
| A duration | `"9h 40m 34s"`, `"99h 57m 37s"`, `"00:00:00"`, a count of seconds | R12/User Management/Get Detail Usage Report of Users API.md:171, R12/User Management/Get Usage Report of Users API.md:79, R12/Discovery Task Management/Get All Discovery Tasks API.md:81 |
| A MAC address | `"AABB.CC80.1300"`, `""` | R12/Topology Management/Get One Ip-Table API.md:103 |
| A LAN segment | `"20.10.14.0/24"`, `"123.20.1.8/29"` | R12/Topology Management/Get One Ip-Table API.md:103 |

## What the sources say

| Source | What it says | Decides |
| --- | --- | --- |
| [Framework design guidelines digest](https://github.com/dotnet/runtime/blob/main/docs/coding-guidelines/framework-design-guidelines-digest.md) | Don't require several objects in main scenarios; if sample code "gets longer than several lines, you need to redesign" | §5, §6 |
| [`IPAddress`](https://learn.microsoft.com/dotnet/api/system.net.ipaddress), [`IPNetwork`](https://learn.microsoft.com/dotnet/api/system.net.ipnetwork), [`PhysicalAddress.Parse`](https://learn.microsoft.com/dotnet/api/system.net.networkinformation.physicaladdress.parse) | The BCL's address, CIDR block and MAC address. Checked on .NET 10: `IPNetwork.TryParse("10.1.1.1/24")` gives `10.1.1.0/24`, so a network drops an interface's host bits; `PhysicalAddress.TryParse` takes `0022.bdf8.19ff`, `00:11:…` and `00-11-…` | §1, §2 |
| [Parsing and formatting interfaces](https://learn.microsoft.com/dotnet/standard/generics/math#parsing-and-formatting-interfaces) | `IParsable<T>`, `ISpanParsable<T>`, `ISpanFormattable`, and the UTF-8 pair; `IPAddress` implements all of them | §2 |
| [Struct design](https://learn.microsoft.com/dotnet/standard/design-guidelines/struct) | A struct is one small immutable value, and its `default` must be valid | §2 |
| [Extensible enums in the Azure SDK](https://learn.microsoft.com/dotnet/api/azure.resourcemanager.storage.models.directoryserviceoption) | A `readonly struct : IEquatable<T>` over a string, for a service value that "may be extended in the future" | §3 |
| [Enum design](https://learn.microsoft.com/dotnet/standard/design-guidelines/enum) | A closed set is an enum; avoid enums for open sets | §3 |
| [Records](https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/record), [`required` members](https://learn.microsoft.com/dotnet/csharp/language-reference/keywords/required), [Breaking change rules](https://github.com/dotnet/runtime/blob/main/docs/coding-guidelines/breaking-change-rules.md) | A positional record's parameters are its constructor and `Deconstruct`; adding, removing or reordering parameters is a break; the compiler reports a `required` member an initializer leaves out | §4 |
| [`IHttpClientBuilder`](https://learn.microsoft.com/dotnet/api/microsoft.extensions.dependencyinjection.ihttpclientbuilder) | A builder interface exposes `Name` and `Services`; its verbs are extensions that register through `Services` | §5 |
| [Options pattern guidance for library authors](https://learn.microsoft.com/dotnet/core/extensions/options-library-authors) | `Add{Service}` on `IServiceCollection`; a namespace that identifies the package, never `Microsoft.Extensions.DependencyInjection` | §5 |
| [Options pattern: validation](https://learn.microsoft.com/dotnet/core/extensions/options#options-validation) | `IValidateOptions<TOptions>` holds the rules; `ValidateOnStart` runs them when the host starts | §5 |
| [Property design](https://learn.microsoft.com/dotnet/standard/design-guidelines/property) | An indexer takes one `int`, `long`, `string`, `object` or enum, and doesn't throw | §6 |
| [Exceptions and performance](https://learn.microsoft.com/dotnet/standard/design-guidelines/exceptions-and-performance) | Beside a member that throws, offer one for the common case where failure is expected | §7 |
| [Creating metrics](https://learn.microsoft.com/dotnet/core/diagnostics/metrics-instrumentation) | A DI-aware library gets its `Meter` from `IMeterFactory`; names are lowercase, dotted, OpenTelemetry's; `MetricCollector<T>` tests them | §8 |
| [Health checks: distribute a health check library](https://learn.microsoft.com/aspnet/core/host-and-deploy/health-checks#distribute-a-health-check-library) | A standalone `IHealthCheck` and an `IHealthChecksBuilder` extension that takes a name, a failure status and tags | §9 |
| [`System.Linq.AsyncEnumerable` in .NET 10](https://learn.microsoft.com/dotnet/core/compatibility/core-libraries/10.0/asyncenumerable) | LINQ over `IAsyncEnumerable<T>` is in the box | §10 |

## Decision

### 1. Values have the BCL's types, read leniently and written exactly

| What | Type | Where |
| --- | --- | --- |
| An address | `IPAddress` | management IPs, gateways, sources and destinations, session and server addresses |
| A MAC address | `PhysicalAddress` | interfaces, One-IP entries and queries |
| A network | `IPNetwork` | LAN segments, network definitions' ranges where they are CIDR blocks |
| A moment | `DateTimeOffset` | logins, logouts, updates, next runs, executions |
| A day | `DateOnly` | dates without a time |
| A time of day | `TimeOnly` | discovery and plugin schedules' start times |
| A duration | `TimeSpan` | timeouts, intervals, spent, online and session times |

A reply is read leniently: each documented form parses, and an empty, missing or unknown value is `null`, never an
error that loses the rest of the reply. A moment without a zone is read as UTC, as the session's expiry already is. A
request is written in the one form the page documents. A field that holds a host name or an address stays `string`
(`IpOrHostname`, an authentication server's `Address`), and so does every id: NetBrain mints them, the docs type them
`string`, and nothing in the SDK computes with them.

### 2. Two NetBrain values, shaped like `IPAddress`

`NetBrainSitePath` (`My Network/HQ/Floor 1`) and `NetBrainInterfaceAddress` (`10.8.3.2/30`: an address and its prefix,
which `IPNetwork` can't hold) are `readonly struct`s that implement exactly what `IPAddress` implements, and
`IEquatable<T>`. A site path has its `Name`, `Parent`, `Segments` and `Append`, and compares ordinally. It names a site
to an area method through `NetBrainSiteSelector.ByPath`, which has an overload for it; there is no implicit conversion,
so a selector always says whether it names a site by path or by id, and `netbrain.Sites[path]` is the handle for one
site. An interface address has `Address`, `PrefixLength` and `Network`. `default` of each is documented: the empty path,
and `0.0.0.0/0`.

### 3. A documented set of values is a type

A numeric code whose values a page lists is a C# enum, and a number NetBrain adds later still reads as its value. A
text value whose set a page lists is an extensible enum: a `readonly struct` over the text, with a static property for
each documented value, equality by text ignoring case (releases differ in case), `ToString()` the text as it came, and
any other text kept. A value no page lists stays `string`.

A value type whose `default` names nothing, the empty site path or an extensible enum without text, stands for "none"
on a reply instead of `null`: a converter on the type can't turn `""` into `null` for a nullable property.

### 4. Every public record is nominal

No public record is positional. What a request must carry is `required`; what a reply may leave out is nullable.
Records the SDK only reads are never constructed by callers outside tests, and keep `init` so tests can.

System.Text.Json treats a C# `required` member as one the JSON must carry, and fails the whole read when a reply
leaves it out. So a record the SDK reads from JSON, alone or as a request it also reads back (an ADT column, a plugin
file), has no `required` member: its non-nullable members get defaults, and the client checks what a request must
carry before it sends it. PowerShell's `[Record]@{...}` cast skips `required` too, which those checks also catch. A
record the SDK builds itself from what the caller asked (a connected switch port's end system) may use `required`.

PowerShell also cannot turn an array into the `IReadOnlyList<T>` a record holds, so a cast with a list in it fails. A
cmdlet parameter that takes a record carries `NetBrainRecordTransformation`, which builds any SDK record from a
hashtable, nested records and lists included, refuses a key the record lacks and names a `required` member left out.

### 5. One builder shape, in and out of dependency injection

```csharp
public interface INetBrainClientBuilder
{
    string Name { get; }
    IServiceCollection Services { get; }
}
```

- `NetBrainClient.CreateBuilder()` returns a `NetBrainClientBuilder` over a container of its own, and `Build()` builds
  that container, resolves the client from it, and hands the client the container to dispose.
- `services.AddNetBrainClient(name)` returns an `INetBrainClientBuilder` over the application's container. The client
  is a keyed singleton (and the unkeyed one for the default name), uses the application's `IHttpClientFactory`,
  logging, `TimeProvider` and `IMeterFactory`, and is disposed by the container, not by a caller.
- Every verb (`With…`, `Use…`, `Allow…`, `Skip…`, `Configure…`, `Bind`) is written once, as a C# 14 extension member
  over `TBuilder : INetBrainClientBuilder`, so a chain keeps the standalone builder's type and still ends in `Build()`.
- `Bind(IConfiguration)` reads the documented keys (`Endpoint`, `UserName`, `Password`, `AuthenticationServer`,
  `TokenUser`, `ClientId`, `ClientSecret`, `Tenant`, `Domain`, `TenantId`, `DomainId`, `ServiceVersion`, `Timeout`,
  `MaxRetries`, `ApplicationName`) without reflection.
- `NetBrainClientOptionsValidator : IValidateOptions<NetBrainClientOptions>` holds the rules. `Build()` runs it, and
  `AddNetBrainClient` registers it with `ValidateOnStart`, so a host stops at start with every broken rule listed.

### 6. A handle on one object, made without a call

Where an area has several operations on one object, an indexer returns a handle that makes no call until asked:
`netbrain.Devices["core1"]`, `netbrain.Sites["My Network/HQ"]`, `netbrain.Discovery["Nightly"]`,
`netbrain.Tenants[id]`, `netbrain.Users["jdoe"]`, `netbrain.Roles["Operators"]`, and the same for benchmarks, device
groups, ADT tables, download libraries, device access policies and external authentication servers. A handle is
named `NetBrain<Thing>Client`, with a qualifying word where the area client has that name; a key with a second part
(a user's authentication server) takes it as an optional argument. A handle's methods are the area's methods for that
key, so there is one implementation of each. Area methods that take a key remain, for a caller with a list of keys.

### 7. Every read by key has a `Find…` beside its `Get…`

`GetAsync` throws `NetBrainNotFoundException`; `FindAsync` returns `null` for the same reply. Handles have both, and so
does each area read by key. A lookup in what was already read is not a read: a device's `GetAttribute(name)` answers
`null` for a name it lacks, as `Type.GetProperty` does, beside the dictionary's indexer and `TryGetValue`.

### 8. Metrics through `IMeterFactory`

Meter `Community.NetBrain`, with OpenTelemetry-style names:

- `netbrain.client.request.duration` (histogram, seconds), tagged with the endpoint's route, the HTTP method, the
  release family and, on failure, the `NetBrainApiErrorKind`.
- `netbrain.client.sign_ins` (counter), tagged with the credential kind and the outcome.
- `netbrain.client.active_sessions` (up-down counter).

No tag holds a user, a token, a host name or a value from a reply.

### 9. A health check

`services.AddHealthChecks().AddNetBrain(clientName)` registers `NetBrainHealthCheck`, which signs in if it must and
reads the product version. Healthy reports the family and version, and any failure is the registration's failure
status with the error kind.

### 10. Short overloads for main scenarios, and streams are the BCL's

A query or request stays an immutable record. Where a method's main scenario sets one or two of its members, the
method gains an overload taking just those, as the Azure guidelines suggest, so the scenario needs no `new`: a device
handle's `GetDataAsync(NetBrainDeviceDataKind.CommandOutput, command: "show version")`. No overload takes a
`Func<TQuery, TQuery>`: beside the device filter's lambda over `NetBrainDevice`, a second lambda overload makes the
compiler report a mistyped filter against the wrong type. The device filter keeps compiling a lambda to NetBrain's
filter. Everything after a stream is LINQ over `IAsyncEnumerable<T>`, from .NET 10's `System.Linq.AsyncEnumerable`,
and no SDK type wraps a stream.

Verbs follow the BCL's and the Azure guidelines' meanings: `Get` materializes and `Enumerate` streams; `Start` submits
work and answers its id, and `RunAndWait` follows it to the end (`Triggers.RunAsync`, which NetBrain answers only when
done, keeps `Run`); `Create` makes a new object, `Update` changes one, `Set` replaces a singleton setting, and `Add`
and `Replace` change a membership. A write NetBrain answers with `success: false` throws, as a refusal does; no write
answers a `bool`. A boolean reads as a statement (`Enabled`, `HasEndDate`, `IsCompleted`), keeping NetBrain's field
name on the wire.

A factory a script calls (a schedule, a benchmark scope, a device query's `With…`) takes arrays: PowerShell binds the
trailing arguments of a call to a `params` array but not to a C# 13 `params` collection, and binds an untyped array
to `T[]` but not to `IReadOnlyList<T>` or `IEnumerable<T>`. A test holds every `params` parameter of the SDK to an
array.

## Rejected

- **`IQueryable<T>` over the API.** NetBrain filters a few device fields by equality and nothing else; `Where` over
  `IQueryable` would promise sorting, comparison and projection it can't send. The device filter is a lambda that
  throws `NotSupportedException` for anything else, which is the honest form.
- **Typed ids** (`NetBrainDeviceId` and the like). Ids are opaque and only passed back; a wrapper type for each adds
  ceremony at every call and catches no mistake the server doesn't.
- **Strict reads.** Failing a reply over one oddly written timestamp, against a server these tests have never seen,
  costs a caller every other field.
- **Lambda overloads over a query**, `Action<TQuery>` over mutable queries as community-zabbix has, or
  `Func<TQuery, TQuery>` as fathom's configure delegates are. Its queries are generated with setters; these are
  immutable records, and a second lambda overload beside the device filter turns a typo into an error about the wrong
  type.

## Consequences

- Every change here breaks 0.1.0-alpha.1 callers; the CHANGELOG lists each under **Breaking**.
- PowerShell binds text to `IPAddress`, `IPNetwork`, `PhysicalAddress`, `NetBrainSitePath` and the extensible enums
  through their `Parse` methods, so admins keep typing `10.0.0.1` and `My Network/HQ`. A cmdlet's duration parameter
  takes a `TimeSpan` through `NetBrainDurationTransformation`: `90s`, `30m` and `00:30:00` work, and a bare number is
  in the unit NetBrain uses for that value, named in the help; PowerShell alone would read `300` as 300 ticks.
- A cmdlet parameter that a piped record fills by property name has that property's type, or PowerShell binds the
  whole record's text before it tries the name.
- A reply value the SDK can't parse is `null`; the raw reply is still available through `NetBrainService.SendAsync`
  and `Invoke-NBApi`.
