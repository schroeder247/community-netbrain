<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Learn PowerShell with NetBrain

This path is for NetBrain administrators who script in PowerShell. It needs no C#, and no programming beyond
PowerShell itself. Each lesson takes about twenty minutes and builds on the one before; each ends with exercises to
try on a lab server and questions to check yourself.

| Lesson | You learn to |
|---|---|
| [1. Connect and look around](01-connect.md) | sign in, see which release your server runs, find commands and their help, move between domains |
| [2. Find and read](02-find-and-read.md) | find devices, sites and interfaces, filter on the server, pipe results, export them |
| [3. Change things safely](03-change-safely.md) | preview a change with -WhatIf, make it, handle secrets, read NetBrain's refusals |
| [4. Long-running work](04-long-running-work.md) | run discovery, benchmarks and path calculations, and wait for them |
| [5. Automate](05-automate.md) | write a scheduled script that signs in without a person, logs and stops on errors |

**Before you start** you need PowerShell 7.6 or later, the module (see [Install](../../start/install.md); the
[quickstart](../../start/quickstart-powershell.md) is a five-minute tour), and a NetBrain account on a lab server, or
on a production server you are careful with. Lessons 3 and 4 change things: use
a lab domain for their exercises.

When you finish, the [how-to guides](../../guides/powershell/index.md) cover single tasks,
[How it works](../../concepts/index.md) explains the ideas behind the module,
[Advanced PowerShell](../../advanced/powershell/index.md) goes deeper, and the
[cmdlet reference](../../reference/Community.NetBrain/Community.NetBrain.md) has every command with its examples. If
you also write C#, the [.NET path](../dotnet/index.md) has the same five lessons for the SDK.
