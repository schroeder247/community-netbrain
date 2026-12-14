<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Calculate a path and save its map

Use this to answer "how does traffic get from here to there" and keep the answer.

## Calculate the path

```powershell
$path = Start-NBPathCalculation 10.1.1.10 10.2.2.20 -Protocol Tcp -DestinationPort 443 -Wait
$path
Get-NBPathCalculation $path.TaskId -Hop | Format-Table
```

`Start-NBPathCalculation` resolves the source's gateway. To choose it yourself:

```powershell
Resolve-NBGateway 10.1.1.10
Resolve-NBGateway 10.1.1.10 | Select-Object -First 1 | Start-NBPathCalculation 10.1.1.10 10.2.2.20 -Wait
```

`-Live` calculates on the live network instead of the baseline; `-Option` sets advanced settings such as
`@{ ContinueWhenDeniedByAcl = $true }` (R10.1 and later).

## Save the map

A NetBrain API stub (set up in NetBrain's API Stub Manager) opens a map; `Export-NBMap` saves it:

```powershell
$tenant = Get-NBTenant -Name 'Initial Tenant'
$domain = Get-NBDomain -Tenant $tenant.Id -Name Production
$map = Invoke-NBTrigger -StubName 'Path check' -TenantId $tenant.Id -DomainId $domain.Id -User admin `
    -Map ([Community.NetBrain.Triggers.NetBrainTriggerPathMap]@{ Source = '10.1.1.10'; Destination = '10.2.2.20' })
$map | Export-NBMap -Path ./maps -Format Visio
```

## Find saved paths

```powershell
Get-NBSavedPath Payroll
```
