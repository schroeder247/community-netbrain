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
    { $_ -in 'V8', 'R11' } { Write-Warning 'This family has no Automation Data Tables: skipping the export.' }
    default { Get-NBAdtTable -Path 'Network/Inventory' | Export-Clixml ./inventory-table.xml }
}
```

`Get-NBProductVersion` shows the exact release, such as R12.1, when the family is not enough.

## Or let the command decide

Without a branch, a command fails in one of two ways on a release that lacks it: a `NetBrainVersion` error when the
whole family lacks it (Automation Data Tables on R11), or a `NetBrainRefused.NotSupported` error when the family has
it but your exact release does not yet (the same tables on R12.0). Both name the release you need, and neither sends
the call. In a script that should skip such a step rather than stop, catch both:

```powershell
try {
    Get-NBAdtTable -Path 'Network/Inventory' -ErrorAction Stop
}
catch [Community.NetBrain.NetBrainVersionException] {
    Write-Warning $_.Exception.Message
}
catch [Community.NetBrain.NetBrainApiException] {
    if ($_.Exception.Kind -ne 'NotSupported') { throw }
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

The [endpoints by release](../../api-versions.md) page lists every endpoint and the releases that document it, and
[SDK coverage by release](../../sdk-coverage.md) which of them have a command.
