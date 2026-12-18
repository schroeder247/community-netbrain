<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# How it works

The ideas behind the SDK and the module, for developers and administrators alike. Each page explains one idea once,
then shows how it looks from C# and from PowerShell, so you can read them in any order and move between the two.
The [decision records](../adr/README.md) hold the reasoning in full.

Read these after the first two lessons of either learning path, when the commands work and you want to know why.

| Concept | Read it when you want to know |
|---|---|
| [Release families](release-families.md) | why one client or module works with NetBrain 7.1 to R13, and what happens when your release lacks a call |
| [Sessions and sign-in](sessions.md) | when the SDK and module sign in and out, and which credential suits a scheduled job |
| [Reading, filtering and paging](reading-and-paging.md) | which filters NetBrain applies, and why stopping early saves calls |
| [Refusals and errors](refusals.md) | how a NetBrain refusal becomes an exception or an error record you can act on |
| [The endpoint catalog](endpoint-catalog.md) | how the project knows which release documents which call, and how to call one with no method or command |
| [Live events and telemetry](live-events-and-telemetry.md) | how to follow Event Console, the audit log, discovery and benchmarks live, and send them to logs and metrics |
| [Secrets and logs](secrets-and-logs.md) | where a password may travel, and what the logs will and will not hold |
| [Output and help](output-and-help.md) | why PowerShell shows the columns it does, and why every example in help works |
| [NetBrain's own documentation](upstream-documentation.md) | why the SDK sometimes tries a second path or reads two spellings of a field |

## Where this fits

The site is laid out as a path from easy to advanced. Concepts are the third step:

1. **Learn**: five lessons, from a first connection to unattended work ([PowerShell](../learn/powershell/index.md),
   [.NET](../learn/dotnet/index.md)).
2. **Do one task**: the how-to guides ([PowerShell](../guides/powershell/index.md), [.NET](../guides/dotnet/index.md)).
3. **Understand**: these pages.
4. **Go further**: the advanced topics ([PowerShell](../advanced/powershell/index.md),
   [.NET](../advanced/dotnet/index.md)).
5. **Look up**: the [cmdlet reference](../reference/Community.NetBrain/Community.NetBrain.md) and the
   [API reference](../../api/index.md).
