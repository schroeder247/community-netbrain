---
_layout: landing
---
<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
<div class="cnb-hero">

# Community NetBrain

<p class="cnb-lead">A .NET SDK and a PowerShell module for the NetBrain REST API, from NetBrain 7.1 to R13. One client
works with every release: it asks the server which release it runs and uses that release's form of each call.</p>

<div class="cnb-actions">
<a class="cnb-primary" href="docs/start/quickstart-powershell.md">PowerShell quickstart</a>
<a class="cnb-primary" href="docs/start/quickstart-dotnet.md">.NET quickstart</a>
<a href="docs/start/install.md">Install</a>
<a href="https://github.com/schroeder247/community-netbrain">Source on GitHub</a>
</div>

</div>

<div class="cnb-cards">
<div class="cnb-card">

### Typed for every release

A service per NetBrain release family, each derived from the one before, so the type you hold says what your server
can do. Calls your release lacks are refused before they are sent.

</div>
<div class="cnb-card">

### Filtered by NetBrain

LINQ and `-Filter` become NetBrain's own filters, and results stream a page at a time: nothing is fetched to be thrown
away.

</div>
<div class="cnb-card">

### Safe by default

One sign-in per client, signed out on dispose; `-WhatIf` on every change; secrets only as `SecureString` or
`PSCredential`, never logged.

</div>
</div>

## Pick your track

| You are | You use | Start here |
|---|---|---|
| A NetBrain administrator who scripts in PowerShell | The `Community.NetBrain` module: more than 200 commands, help with examples for each | [Learn PowerShell with NetBrain](docs/learn/powershell/index.md) |
| A developer who writes C# against NetBrain | The `Community.NetBrain.Sdk` library for .NET 10 and .NET 11 | [Learn the .NET SDK](docs/learn/dotnet/index.md) |

The two tracks run side by side: each lesson, guide and advanced page links to its counterpart in the other, and the
concepts are shared. The module is built on the SDK, so what you learn in one carries over to the other.

## From easy to advanced

| Step | For | PowerShell | .NET |
|---|---|---|---|
| 0. Start | five minutes from install to live data | [Quickstart](docs/start/quickstart-powershell.md) | [Quickstart](docs/start/quickstart-dotnet.md) |
| 1. Learn | your first hours: five lessons, from a first connection to unattended work, each with exercises | [Learning path](docs/learn/powershell/index.md) | [Learning path](docs/learn/dotnet/index.md) |
| 2. Do one task | a job to get done today, start to finish | [How-to guides](docs/guides/powershell/index.md) | [How-to guides](docs/guides/dotnet/index.md) |
| 3. Understand | why it works the way it does: release families, sessions, paging, refusals | [How it works](docs/concepts/index.md) | [How it works](docs/concepts/index.md) |
| 4. Go further | scripts and applications others rely on | [Advanced PowerShell](docs/advanced/powershell/index.md) | [Advanced .NET](docs/advanced/dotnet/index.md) |
| 5. Look it up | every command, type and member | [Cmdlet reference](docs/reference/Community.NetBrain/Community.NetBrain.md) | [API reference](api/index.md) |

The advanced pages cover, for PowerShell, pipelines, error handling by kind, scripts for several releases and the SDK
underneath the module; for .NET, fluent builders and immutable queries, LINQ translated to NetBrain's own filters,
writing for several releases through the type hierarchy, and the HTTP pipeline, concurrency and tracing.

## Help and practice

The [wiki](https://github.com/schroeder247/community-netbrain/wiki) has what this site does not: [learning paths](https://github.com/schroeder247/community-netbrain/wiki/Learning-Paths) that say what to read in which
order, worked tutorials, copy-and-adapt recipes for [PowerShell](https://github.com/schroeder247/community-netbrain/wiki/Recipes-PowerShell) and [.NET](https://github.com/schroeder247/community-netbrain/wiki/Recipes-dotnet),
the [FAQ](https://github.com/schroeder247/community-netbrain/wiki/FAQ) and [troubleshooting](https://github.com/schroeder247/community-netbrain/wiki/Troubleshooting).

## Reports

- [Endpoints by release](docs/api-versions.md): every endpoint NetBrain documents, and the releases that document it.
- [Defects in NetBrain's documentation](docs/upstream-defects.md), with how this project works around each.
- [Log events](docs/reference/log-events.md): every event the SDK logs, by id.

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. It is provided as is,
without warranty of any kind: see [licence, trademarks and warranty](docs/LEGAL.md).
