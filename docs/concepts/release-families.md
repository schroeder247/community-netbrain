<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Release families

NetBrain's REST API had one breaking release, R10.1, and every release since only adds endpoints. The project groups
NetBrain's releases into four **families**, each a run of releases with one surface:

| Family | Releases | `NetBrainServiceVersion` |
|---|---|---|
| 8.x | 7.1 to R10.0a | `V8` |
| R11 | R10.1 to R11.1b | `R11` |
| R12 | R12 to R12.3a | `R12` |
| R13 | R13 | `R13` |

A client asks the server its release (Get Product Version) the first time it needs to, and from then on uses its
family's form of each call. You can name the family yourself and skip the question.

## In C#: a type per family

Each family is a service type. The shared core, `NetBrainService`, has every call the families share. The 8.x
family's service derives from it and overrides the calls R10.1 changed. R11's derives from the core too, and each
family after it derives from the one before and adds what its release added.

```mermaid
classDiagram
    NetBrainService <|-- NetBrainV8Service
    NetBrainService <|-- NetBrainR11Service
    NetBrainR11Service <|-- NetBrainR12Service
    NetBrainR12Service <|-- NetBrainR13Service
```

So code that needs R12 says so in a type, and the compiler holds it to that: a method that takes a
`NetBrainR12Service` cannot be handed an 8.x server's service. `GetServiceAsync()` answers the service of the
server's family; `GetServiceAsync<NetBrainR12Service>()` answers it only when the server is R12 or later, and
otherwise throws `NetBrainApiException` with `Kind` `NotSupported` before anything but the release question is sent.

Where a family changed an area, its service overrides the area's property with a derived client: `NetBrainR12Service.Devices`
is a `NetBrainR12DevicesClient`, with the calls R12 added. No cast is needed.

- Lesson: [1. A first client](../learn/dotnet/01-first-client.md)
- Guide: [Support several NetBrain releases](../guides/dotnet/several-releases.md)
- Advanced: [Write for several releases](../advanced/dotnet/release-families.md)

## In PowerShell: one set of commands

The module has one command per task, whatever the release. Each command uses its family's form of the call, and a
command your server's release lacks stops with a `NetBrainRefused.NotSupported` error naming the release it needs.
Each command's help says in its synopsis the first release that has it, such as "(R12.3 and later)".

```powershell
Get-NBProductVersion
```

- Lesson: [1. Connect and look around](../learn/powershell/01-connect.md)
- Advanced: [Scripts for several releases](../advanced/powershell/several-releases.md)

Within a family, a later release can add calls (R12.1 added Automation Data Tables). Each call is also checked against
the exact release your server reports: see [The endpoint catalog](endpoint-catalog.md).

The reasoning is in [ADR 0002](../adr/0002-version-services.md); which family documents which endpoint is in
[endpoints by release](../api-versions.md), and which the SDK covers in [SDK coverage by release](../sdk-coverage.md).
