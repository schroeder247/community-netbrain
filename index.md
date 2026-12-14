<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Community NetBrain

An unofficial .NET SDK and PowerShell module for the NetBrain REST API, from NetBrain 7.1 to R13. One client works
with every release: it asks the server which release it runs and uses that release's form of each call.

## Pick your track

| You are | You use | Start here |
|---|---|---|
| A NetBrain administrator who scripts in PowerShell | The `Community.NetBrain` module: 208 commands, help with examples for each | [Learn PowerShell with NetBrain](docs/learn/powershell/index.md) |
| A developer who writes C# against NetBrain | The `Community.NetBrain.Sdk` library for .NET 10 and .NET 11 | [Learn the .NET SDK](docs/learn/dotnet/index.md) |

The two tracks run side by side: each lesson, guide and advanced page links to its counterpart in the other, and the
concepts are shared. The module is built on the SDK, so what you learn in one carries over to the other.

## From easy to advanced

| Step | For | PowerShell | .NET |
|---|---|---|---|
| 1. Learn | your first hours: five lessons, from a first connection to unattended work, each with exercises | [Learning path](docs/learn/powershell/index.md) | [Learning path](docs/learn/dotnet/index.md) |
| 2. Do one task | a job to get done today, start to finish | [How-to guides](docs/guides/powershell/index.md) | [How-to guides](docs/guides/dotnet/index.md) |
| 3. Understand | why it works the way it does: release families, sessions, paging, refusals | [How it works](docs/concepts/index.md) | [How it works](docs/concepts/index.md) |
| 4. Go further | scripts and applications others rely on | [Advanced PowerShell](docs/advanced/powershell/index.md) | [Advanced .NET](docs/advanced/dotnet/index.md) |
| 5. Look it up | every command, type and member | [Cmdlet reference](docs/reference/Community.NetBrain/Community.NetBrain.md) | [API reference](api/index.md) |

The advanced pages cover, for PowerShell, pipelines, error handling by kind, scripts for several releases and the SDK
underneath the module; for .NET, fluent builders and immutable queries, LINQ translated to NetBrain's own filters,
writing for several releases through the type hierarchy, and the HTTP pipeline, concurrency and tracing.

## Reports

- [Endpoints by release](docs/api-versions.md): every endpoint NetBrain documents, and the releases that document it.
- [Defects in NetBrain's documentation](docs/upstream-defects.md), with how this project works around each.
- [Log events](docs/reference/log-events.md): every event the SDK logs, by id.

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. It is provided as is,
without warranty of any kind: see [licence, trademarks and warranty](docs/LEGAL.md).
