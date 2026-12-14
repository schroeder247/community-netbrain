<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Scripts for several releases

Read [Release families](../../concepts/release-families.md) first. The module's commands already send each release
its own form of each call, so most scripts need no branches at all. This page is for the rest.

## Branch on the family

A connection knows its server's family:

```powershell
$family = (Get-NBConnection -Current).ServiceVersion
switch ($family) {
    'V8'    { Write-Warning 'The 8.x family has no neighbor call: skipping the topology report.' }
    default { Get-NBNeighbor core1, core2 | Export-Csv ./neighbors.csv -NoTypeInformation }
}
```

`Get-NBProductVersion` shows the exact release, such as R12.1, when the family is not enough.

## Or let the command decide

Without a branch, a command the release lacks stops with a `NetBrainVersion` error. In a script that should skip
such a step rather than stop, catch it:

```powershell
try {
    Get-NBNeighbor core1 -ErrorAction Stop
}
catch [Community.NetBrain.NetBrainVersionException] {
    Write-Warning $_.Exception.Message
}
```

## Check the catalog

`Get-NBApiEndpoint` answers which families document an endpoint, from NetBrain's own documentation of each release,
with or without a connection:

```powershell
Get-NBApiEndpoint -Path /V1/CMDB/Topology/Devices/Neighbors -All | Format-List Method, Path, ServiceVersions
Get-NBApiEndpoint -ServiceVersion R13 -Area 'Devices Management'
```

## Endpoints without a command

`Invoke-NBApi` calls any endpoint NetBrain documents, after checking that your server's family documents it, and
writes the reply as objects. It supports `-WhatIf` like any command that changes NetBrain:

```powershell
Invoke-NBApi /V1/CMDB/Sites/ChildSites -Query @{ sitePath = 'My Network' }
Get-NBApiEndpoint -Path /V1/CMDB/Sites/ChildSites | Invoke-NBApi -Query @{ sitePath = 'My Network' }
```

The [endpoints by release](../../api-versions.md) page lists every endpoint and the releases that document it.
