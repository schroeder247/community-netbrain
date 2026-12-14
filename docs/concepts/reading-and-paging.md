<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Reading, filtering and paging

NetBrain answers long lists a page at a time. The SDK and the module read pages only as you consume them, and send
filters to NetBrain rather than fetching everything to filter here.

## Filters NetBrain applies

NetBrain's device list filters by hostname, management address and attribute values, all of them at once. Anything
the SDK or module sends as a filter crosses the network only for the matching devices. Anything else (a prefix, a
range, a comparison) has to be filtered after reading, and is best applied to a list NetBrain has already narrowed.

## Paging on demand

Results stream: the next page is fetched only when you ask for its first item. Stopping early, with `break` in C#
or `Select-Object -First` in PowerShell, stops the paging; no page past the last you read is fetched.

## In C#

`Devices.EnumerateAsync` answers an `IAsyncEnumerable<NetBrainDevice>`. Give it a `NetBrainDeviceQuery`, or a LINQ
predicate the SDK translates to NetBrain's filter. A predicate NetBrain cannot apply is refused with
`NotSupportedException` when you call, never quietly run here over every device.

- Lesson: [2. Read data](../learn/dotnet/02-read-data.md)
- Advanced: [LINQ and the server](../advanced/dotnet/linq.md) and [Fluent builders and queries](../advanced/dotnet/builders.md)

## In PowerShell

`Get-NBDevice -Filter @{ vendor = 'Cisco' }` is sent to NetBrain; `Where-Object` runs here, on what came back. Put
what NetBrain can filter in `-Filter` and the rest in `Where-Object`:

```powershell
Get-NBDevice -Filter @{ vendor = 'Cisco' } | Where-Object Model -like 'ISR*' | Select-Object -First 10
```

- Lesson: [2. Find and read](../learn/powershell/02-find-and-read.md)
- Advanced: [Pipelines and objects](../advanced/powershell/pipelines.md)
