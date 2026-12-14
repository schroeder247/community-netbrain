<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Advanced PowerShell

These pages are for administrators who have finished the [learning path](../../learn/powershell/index.md) and write
scripts that others rely on: scripts that move many objects through the pipeline, act on each kind of failure, run
against servers on different releases, and reach past the module's commands when they need to. No C# is needed,
though the last page shows how to use the SDK underneath the module when you want it.

| Page | You learn |
|---|---|
| [Pipelines and objects](pipelines.md) | how commands bind from the pipeline, how to keep it streaming, and how to write functions that join in |
| [Errors you can act on](errors.md) | the module's error ids, catching by kind, retrying what is busy, and carrying on past one bad item |
| [Scripts for several releases](several-releases.md) | branching on the release family, checking the catalog, and calling endpoints with no command |
| [The SDK from PowerShell](sdk-from-powershell.md) | the .NET objects behind a connection, for the rare call a command does not cover |

The ideas behind these pages are in [How it works](../../concepts/index.md). The same depth for C# is in
[Advanced .NET](../dotnet/index.md).
