<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Advanced .NET

These pages are for developers who have finished the [learning path](../../learn/dotnet/index.md) and want the whole
of the SDK's design: how its builders compose, what its LINQ sends to NetBrain, how its types carry NetBrain's
releases, and how it fits an application's HTTP stack, tracing and threads. Each page explains a design, then shows it
in compiled code.

| Page | You learn |
|---|---|
| [Fluent builders and queries](builders.md) | every option of the client builder, and immutable queries you share and refine |
| [LINQ and the server](linq.md) | which predicates become NetBrain's own filter, which are refused, and how to finish the job with LINQ for `IAsyncEnumerable<T>` |
| [Write for several releases](release-families.md) | the service hierarchy, writing methods against the lowest family they need, and querying the endpoint catalog |
| [Concurrency, lifetime and the HTTP pipeline](http-pipeline.md) | sharing a client, proxies and handlers of your own, retries, tracing, and several servers in one container |

The concepts behind these pages are in [How it works](../../concepts/index.md). The same depth for PowerShell is in
[Advanced PowerShell](../powershell/index.md).
