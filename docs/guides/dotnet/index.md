<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# .NET how-to guides

Each guide does one task and assumes you can build a client ([the learning path](../../learn/dotnet/index.md) covers
that). Every sample is compiled with the SDK in the project's build.

- [Change sites in a transaction](site-transactions.md): create sites and move devices, committed together.
- [Support several NetBrain releases](several-releases.md): branch on the release family, and check the catalog.
- [Test code that uses the SDK](testing.md): test doubles from the SDK's own types, no server needed.
- [Log and diagnose](logging.md): the events the SDK logs and how to filter them.
- [Send NetBrain's events to OpenTelemetry](telemetry.md): watch Event Console, the audit log, discovery and benchmarks as logs, traces and metrics.

For the design behind these tasks, see [Advanced .NET](../../advanced/dotnet/index.md). The PowerShell guides are
[here](../powershell/index.md).
