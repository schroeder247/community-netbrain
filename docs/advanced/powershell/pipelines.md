<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Pipelines and objects

## How commands bind

The module's commands take their subject from the pipeline **by property name**: a command with a `-Hostname`
parameter takes the `Hostname` of whatever object reaches it, a device or a row of a CSV file alike.

```powershell
Get-NBDevice -Filter @{ site = 'My Network/US/HQ' } | Get-NBNeighbor
Import-Csv ./devices.csv | Get-NBDeviceConfiguration
```

The first line gets every HQ device's neighbors, the second the configuration of each hostname in a CSV file with a
`Hostname` column. Some parameters also bind by value, such as `-Hostname` of `Add-NBSiteDevice`, which takes plain
strings. Each command's help lists, under each parameter, whether it accepts pipeline input and how.

A parameter that does not bind from the pipeline, such as `-Name` and `-Value` of `Set-NBDeviceAttribute`, is set
per object with `ForEach-Object`:

```powershell
Import-Csv ./racks.csv | ForEach-Object {
    Set-NBDeviceAttribute -Hostname $_.Hostname -Name rackPosition -Value $_.Rack -WhatIf
}
```

## Keep it streaming

Commands that list write each object as NetBrain pages it in. Keep the pipeline streaming and you keep that:

- `Select-Object -First 10` stops the paging after ten; nothing past the page that held the tenth is fetched.
- `Sort-Object`, `Group-Object` and assigning to a variable read everything first. That is fine for a report, but put
  `-Filter` and `Select-Object -First` before them, not after.
- `foreach ($d in Get-NBDevice)` reads every device before the loop starts; `Get-NBDevice | ForEach-Object` starts at
  once.

## Shape the output

The default views show a few columns. The objects hold everything, so select what a report needs:

```powershell
Get-NBDevice -Filter @{ vendor = 'Cisco' } -AllAttributes |
    Select-Object Hostname, Model, SoftwareVersion, @{ n = 'Rack'; e = { $_.GetAttribute('rackPosition') } } |
    Export-Csv ./cisco.csv -NoTypeInformation
```

`GetAttribute` reads any attribute as text, customized ones included, when `-AllAttributes` asked NetBrain for them.
`Group-Object` summarises:

```powershell
Get-NBDevice -Filter @{ vendor = 'Cisco' } | Group-Object Model -NoElement | Sort-Object Count -Descending
```

## Write functions that join in

A function of your own joins the pipeline the same way, with `ValueFromPipelineByPropertyName`:

```powershell
function Get-StaleDevice {
    [CmdletBinding()]
    param(
        [Parameter(Mandatory, ValueFromPipelineByPropertyName)]
        [string] $Hostname,
        [Parameter(ValueFromPipelineByPropertyName)]
        [Nullable[datetimeoffset]] $LastDiscovered,
        [int] $Days = 30
    )
    process {
        if ($null -eq $LastDiscovered -or $LastDiscovered -lt [datetimeoffset]::Now.AddDays(-$Days)) {
            [pscustomobject]@{ Hostname = $Hostname; LastDiscovered = $LastDiscovered }
        }
    }
}

Get-NBDevice -Filter @{ site = 'My Network/US/HQ' } | Get-StaleDevice -Days 14
```

Do the work in `process`, once per object, and the function streams like the module's own commands.

## Several connections in one pipeline

`-Connection` takes a connection by object or by name, so one pipeline can read from one server and write to
another:

```powershell
Get-NBDevice -Filter @{ site = 'My Network/US/HQ' } -Connection prod |
    ForEach-Object { Set-NBDeviceAttribute $_.Hostname contact $_.Contact -Connection lab -WhatIf }
```

The [several servers guide](../../guides/powershell/several-servers.md) sets up the named connections.
