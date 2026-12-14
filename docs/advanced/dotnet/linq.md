<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# LINQ and the server

`Devices.EnumerateAsync` and `NetBrainDeviceQuery.Where` take an `Expression<Func<NetBrainDevice, bool>>`, not a
delegate. The SDK reads the expression and turns it into NetBrain's own filter, so only matching devices cross the
network. What it cannot turn into a filter it refuses, rather than fetching every device to filter here.

## What becomes NetBrain's filter

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#server-side)]

| You write | NetBrain is sent |
|---|---|
| `d.Hostname == x`, `d.ManagementIp == x` | a hostname or management address to match |
| `list.Contains(d.Hostname)`, `list.Contains(d.ManagementIp)` | several, any of which matches |
| `d.Vendor == x` and the other named fields: `DeviceType`, `Model`, `SoftwareVersion`, `SerialNumber`, `Site`, `Location`, `Contact`, `Description`, `AssetTag`, `Layer` | an attribute value to match |
| `d.GetAttribute("name") == x` | any attribute, customized ones included |
| `a && b` | both |

Either side of `==` may be the device. The value may be a constant, a local variable, or a field or property of one:
the SDK reads captured values without compiling the expression, so this works where dynamic code cannot run, such as
in a Native AOT application.

## What is refused

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#refused)]

`||`, `!=`, `StartsWith`, comparisons with `null`, two device fields compared with each other, and any field not
in the table are refused with `NotSupportedException` when you call `EnumerateAsync`, before anything is sent. The
message lists what can be sent. This is deliberate: a quiet fallback would turn a query for three devices into a read
of every device in the domain.

## Finish on the client

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#client-side)]

.NET 10 has LINQ for `IAsyncEnumerable<T>` built in (`System.Linq.AsyncEnumerable`): `Where`, `Select`, `Take`,
`CountBy`, `ToListAsync` and the rest. Narrow on the server with what NetBrain can filter, then apply the rest here.
Operators that stop early, such as `Take` and `FirstAsync`, stop the paging too: no page past the one that held the
last item you read is fetched.

The same split in PowerShell is `-Filter` and `Where-Object`: see
[Reading, filtering and paging](../../concepts/reading-and-paging.md).

## The catalog is data too

The endpoint catalog is an ordinary list, so LINQ to Objects answers questions about NetBrain's releases:

[!code-csharp[](../../../samples/NetBrain.Samples/Advanced.cs#catalog)]
