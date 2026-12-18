<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Learn the .NET SDK

This path is for developers who manage NetBrain from C#. Each lesson builds on the one before and ends with exercises
and questions to check yourself. Every code sample on these pages is compiled with the SDK in the project's build
(`samples/NetBrain.Samples`), so it matches the SDK you have.

| Lesson | You learn to |
|---|---|
| [1. A first client](01-first-client.md) | build a client, get your server's service, and use the release family's type |
| [2. Read data](02-read-data.md) | stream devices with server-side filters, read sites, and reach every attribute |
| [3. Changes and refusals](03-changes-and-refusals.md) | make changes and handle NetBrain's refusals by kind |
| [4. Long-running work](04-long-running-work.md) | start NetBrain tasks and wait for the run you started |
| [5. In an application](05-in-an-application.md) | register clients with dependency injection, log, test, and call any endpoint |

**Before you start** you need the .NET 10 or .NET 11 SDK and a NetBrain account on a lab server. The SDK is not on
NuGet yet: [Install](../../start/install.md) shows how to pack it into a local package source, and the
[quickstart](../../start/quickstart-dotnet.md) is a five-minute tour.

When you finish, the [how-to guides](../../guides/dotnet/index.md) cover single tasks,
[How it works](../../concepts/index.md) explains the design, [Advanced .NET](../../advanced/dotnet/index.md) goes
deeper, and the [API reference](../../../api/index.md) documents every type. If you also script in PowerShell, the
[PowerShell path](../powershell/index.md) has the same five lessons for the module.
