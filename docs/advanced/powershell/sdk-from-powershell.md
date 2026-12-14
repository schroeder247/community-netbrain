<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# The SDK from PowerShell

The module is built on the .NET SDK, and a connection carries the SDK's objects. When a command does not do exactly
what you need, and `Invoke-NBApi` is too raw, you can use the SDK directly, on the same session as your commands.

## What a connection holds

```powershell
$connection = Get-NBConnection -Current
$connection.ServiceVersion    # the release family
$connection.Service           # the SDK service for that family, such as a NetBrainR12Service
$connection.Client            # the SDK client: its endpoint, its catalog
```

`Service` is the same object the commands use, so calls through it share the connection's session, tenant and
domain, and sign out with it.

## Calling it

The SDK's methods are asynchronous. From PowerShell, wait for each one with `GetAwaiter().GetResult()`:

```powershell
$netbrain = (Get-NBConnection -Current).Service
$device = $netbrain.Devices.GetAsync('core1').GetAwaiter().GetResult()
$device.Attributes.Keys
```

A method that lists, such as `Devices.EnumerateAsync`, answers an `IAsyncEnumerable`, which PowerShell cannot
iterate directly. Use the command (`Get-NBDevice`) for lists.

The [API reference](../../../api/index.md) documents every type and method, and [Advanced .NET](../dotnet/index.md)
explains the SDK's design.

## When to use it

Use a command when there is one: it streams, supports `-WhatIf`, writes errors you can catch by id, and has help with
examples. Reach for the SDK for the rare call the commands do not expose, for exploring the SDK before writing C#,
or for reading the [endpoint catalog](../../concepts/endpoint-catalog.md) as objects:

```powershell
[Community.NetBrain.NetBrainClient]::Catalog.Endpoints | Group-Object Area | Sort-Object Count -Descending
```

A refusal from an SDK call arrives as a `MethodInvocationException` wrapping the `NetBrainApiException`, without the
module's error id: `$_.Exception.InnerException.Kind` reads its kind.
