<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 2. Find and read

In this lesson you find devices, sites and interfaces, let NetBrain do the filtering, pipe one command into the next,
and export what you found.

> [!NOTE]
> Writing C# instead? The same lesson for the SDK is [2. Read data](../dotnet/02-read-data.md).
> The ideas behind this lesson: [Reading, filtering and paging](../../concepts/reading-and-paging.md).

## Devices

```powershell
Get-NBDevice core1, core2
Get-NBDevice -Filter @{ vendor = 'Cisco'; site = 'My Network/US/HQ' }
```

`-Filter` is sent to NetBrain, which answers only the matching devices: nothing is fetched to be thrown away.
Results stream as NetBrain pages them, so `Select-Object -First` stops early without reading the rest:

```powershell
Get-NBDevice -Filter @{ vendor = 'Cisco' } | Select-Object -First 10
```

## What you see, and what is there

Each kind of record has a default view of the columns an administrator scans for: a device's hostname, address,
type, vendor, model, site and description. Ids and raw data stay on the object. To see every property:

```powershell
Get-NBDevice core1 | Format-List *
```

`-AllAttributes` asks NetBrain for every attribute, customized ones included.

## Sites, and the pipeline

```powershell
Get-NBSite 'My Network/US' -Recurse
Get-NBSite 'My Network/US' -Recurse | Where-Object Type -eq 'Leaf' | Get-NBSiteDevice
```

The second line pipes each leaf site into `Get-NBSiteDevice`. Commands take their subject from the pipeline,
either the object itself or a property of the same name: a site's `Path` binds to `-Path`, a device's
`Hostname` to `-Hostname`. Each command's help says, under INPUTS, what it takes.

## Inside a device

```powershell
Get-NBInterface core1
Get-NBDeviceConfiguration core1
Get-NBDeviceData core1 -Table routeTable
```

NetBrain holds configurations and data tables from its last benchmark: `Get-NBDeviceData` reads that baseline.

## Export

```powershell
Get-NBSiteDevice 'My Network/US/HQ' | Export-Csv ./hq-devices.csv -NoTypeInformation
```

## Exercises

1. Count your Cisco devices without fetching any other vendor's.
2. Find the five devices discovered most recently. (Hint: `Sort-Object LastDiscovered -Descending`.)
3. List the interfaces of every device in one site.
4. Save one device's configuration to a file.

## Check yourself

<details><summary>Why is <code>Get-NBDevice -Filter @{ vendor = 'Cisco' }</code> better than <code>Get-NBDevice | Where-Object Vendor -eq 'Cisco'</code>?</summary>

The filter runs on the NetBrain server, which answers only Cisco devices. `Where-Object` runs here, after every
device has crossed the network.
</details>

<details><summary>How do you see a property the default view does not show?</summary>

`Format-List *` or `Select-Object *` shows every property; a property is also there to use by name, as in
`(Get-NBDevice core1).Id`.
</details>

<details><summary>Exercise 1: one answer</summary>

`(Get-NBDevice -Filter @{ vendor = 'Cisco' } | Measure-Object).Count`
</details>

Next: [3. Change things safely](03-change-safely.md).
