<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Learning paths

Pick the path that matches what you do, and follow it in order. Each step says how long it takes and what you can do
after it. The steps link to the documentation site, where the full pages are.

## NetBrain administrator, scripting in PowerShell

| # | Step | Time | Afterwards you can |
|---|---|---|---|
| 1 | [Install](../docs/start/install.md) | 10 min | import the module |
| 2 | [Quickstart: PowerShell](../docs/start/quickstart-powershell.md) | 5 min | connect, read devices and preview a change |
| 3 | [Lesson 1: Connect and look around](../docs/learn/powershell/01-connect.md) | 20 min | find any command and read its help, move between domains |
| 4 | [Lesson 2: Find and read](../docs/learn/powershell/02-find-and-read.md) | 20 min | filter on the server, pipe results, export them |
| 5 | [Lesson 3: Change things safely](../docs/learn/powershell/03-change-safely.md) | 20 min | make changes with -WhatIf first, handle secrets and refusals |
| 6 | [Lesson 4: Long-running work](../docs/learn/powershell/04-long-running-work.md) | 20 min | run discovery, benchmarks and path calculations and wait for them |
| 7 | [Lesson 5: Automate](../docs/learn/powershell/05-automate.md) | 20 min | write a scheduled script that signs in without a person |
| 8 | [Tutorial: nightly inventory](Tutorial-Nightly-Inventory-PowerShell) | 30 min | put it all together in a job you can schedule |
| 9 | [PowerShell recipes](Recipes-PowerShell) and the [how-to guides](../docs/guides/powershell/index.md) | as needed | get single jobs done |
| 10 | [Advanced PowerShell](../docs/advanced/powershell/index.md) | 1 hour | write scripts others rely on, across several releases |

## Developer, writing C#

| # | Step | Time | Afterwards you can |
|---|---|---|---|
| 1 | [Install](../docs/start/install.md) | 10 min | reference the package |
| 2 | [Quickstart: .NET](../docs/start/quickstart-dotnet.md) | 5 min | build a client and list devices |
| 3 | [Lesson 1: A first client](../docs/learn/dotnet/01-first-client.md) | 20 min | pick the service for your server's release |
| 4 | [Lesson 2: Read data](../docs/learn/dotnet/02-read-data.md) | 20 min | filter with LINQ and immutable queries, page as you go |
| 5 | [Lesson 3: Changes and refusals](../docs/learn/dotnet/03-changes-and-refusals.md) | 20 min | change sites in a transaction, branch on a refusal's kind |
| 6 | [Lesson 4: Long-running work](../docs/learn/dotnet/04-long-running-work.md) | 20 min | run and wait for discovery and path calculations |
| 7 | [Lesson 5: In an application](../docs/learn/dotnet/05-in-an-application.md) | 20 min | use dependency injection, logging and tests |
| 8 | [Tutorial: inventory report](Tutorial-Inventory-Report-dotnet) | 30 min | build a complete console tool |
| 9 | [.NET recipes](Recipes-dotnet) and the [how-to guides](../docs/guides/dotnet/index.md) | as needed | get single jobs done |
| 10 | [Advanced .NET](../docs/advanced/dotnet/index.md) | 1 hour | use builders, LINQ translation, release families and the HTTP pipeline in depth |

## Supporting several NetBrain releases

For anyone whose scripts or code must run against more than one NetBrain release:

1. [Release families](../docs/concepts/release-families.md): why there are five services, and what changed at R10.1.
2. [Endpoints by release](../docs/api-versions.md): what each release documents.
3. [Scripts for several releases](../docs/advanced/powershell/several-releases.md) or
   [Write for several releases](../docs/advanced/dotnet/release-families.md).

## Contributing

1. [CONTRIBUTING.md](../CONTRIBUTING.md): build gates, tests and how to support a new NetBrain release.
2. [Decision records](../docs/adr/README.md): why the project works the way it does.
3. [API design principles](../docs/adr/0009-api-design-principles.md): the standard new APIs follow.
