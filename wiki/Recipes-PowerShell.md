<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# PowerShell recipes

Short answers to common jobs. Each assumes you are connected (`Connect-NBServer`, see the
[quickstart](../docs/start/quickstart-powershell.md)) and links to the command's full reference. Try anything that
changes NetBrain with `-WhatIf` first. The [how-to guides](../docs/guides/powershell/index.md) cover larger tasks
start to finish.

- **Inventory:** [Count devices by vendor](#count-devices-by-vendor) · [Find a device by part of its name](#find-a-device-by-part-of-its-name) · [Save every configuration in a site](#save-every-configuration-in-a-site) · [Set an attribute on many devices](#set-an-attribute-on-many-devices) · [Remove decommissioned devices](#remove-decommissioned-devices)
- **Operations:** [Acknowledge today's errors](#acknowledge-todays-errors) · [Watch events as they happen](#watch-events-as-they-happen) · [Trace a path between two addresses](#trace-a-path-between-two-addresses)
- **Administration:** [See who signed in today](#see-who-signed-in-today) · [Check your permissions before a change](#check-your-permissions-before-a-change) · [Compare sites on two servers](#compare-sites-on-two-servers) · [Call an endpoint that has no command](#call-an-endpoint-that-has-no-command)

## Count devices by vendor

```powershell
Get-NBDevice | Group-Object Vendor -NoElement | Sort-Object Count -Descending
```

Reference: [Get-NBDevice](../docs/reference/Community.NetBrain/Get-NBDevice.md)

## Find a device by part of its name

```powershell
Find-NBDevice core -First 20 | Get-NBDevice
```

`Find-NBDevice` searches as NetBrain's search box does and pipes the names into `Get-NBDevice`.
Reference: [Find-NBDevice](../docs/reference/Community.NetBrain/Find-NBDevice.md)

## Save every configuration in a site

```powershell
New-Item -ItemType Directory -Force ./configs | Out-Null
Get-NBSiteDevice 'My Network/US/HQ' | ForEach-Object {
    (Get-NBDeviceConfiguration $_.Hostname).Configuration | Set-Content "./configs/$($_.Hostname).cfg"
}
```

Reference: [Get-NBDeviceConfiguration](../docs/reference/Community.NetBrain/Get-NBDeviceConfiguration.md)

## Set an attribute on many devices

```powershell
Get-NBDevice -Filter @{ model = 'ISR4451' } | ForEach-Object {
    Set-NBDeviceAttribute $_.Hostname contact 'NOC, +1 555 0100' -WhatIf
}
```

Remove `-WhatIf` once the list is right. Reference: [Set-NBDeviceAttribute](../docs/reference/Community.NetBrain/Set-NBDeviceAttribute.md)

## Remove decommissioned devices

```powershell
Get-NBDevice -Filter @{ site = 'My Network/Decommissioned' } | Remove-NBDevice -WhatIf
```

`-WhatIf` lists what would be deleted and deletes nothing. Reference: [Remove-NBDevice](../docs/reference/Community.NetBrain/Remove-NBDevice.md)

## Acknowledge today's errors

```powershell
Get-NBEvent -Level Error -Start (Get-Date).Date | Set-NBEvent -Acknowledge
```

Reference: [Get-NBEvent](../docs/reference/Community.NetBrain/Get-NBEvent.md), [Set-NBEvent](../docs/reference/Community.NetBrain/Set-NBEvent.md)

## Watch events as they happen

```powershell
Watch-NBEvent -Level Error, Warning | Format-Table LastTime, Level, Device, Description
```

Writes each new or changed event until Ctrl+C. Reference: [Watch-NBEvent](../docs/reference/Community.NetBrain/Watch-NBEvent.md),
and [Live events and telemetry](../docs/concepts/live-events-and-telemetry.md) for how watching works.

## Trace a path between two addresses

```powershell
Start-NBPathCalculation 10.1.1.10 10.2.2.20 -Wait
```

Reference: [Start-NBPathCalculation](../docs/reference/Community.NetBrain/Start-NBPathCalculation.md), and the
guide [Calculate a path and save its map](../docs/guides/powershell/paths-and-maps.md).

## See who signed in today

```powershell
Get-NBAuditLog -Start (Get-Date).Date -End (Get-Date) -Module Login
```

Reference: [Get-NBAuditLog](../docs/reference/Community.NetBrain/Get-NBAuditLog.md)

## Check your permissions before a change

```powershell
Test-NBPermission accessToLiveNetwork, executeNetworkChange
```

Reference: [Test-NBPermission](../docs/reference/Community.NetBrain/Test-NBPermission.md)

## Compare sites on two servers

```powershell
$credential = Get-Credential
Connect-NBServer nb-prod.example.com -Credential $credential -Name prod -Tenant 'Initial Tenant' -Domain Production
Connect-NBServer nb-lab.example.com -Credential $credential -Name lab -Tenant 'Initial Tenant' -Domain Lab -NoDefault
Compare-Object (Get-NBSite 'My Network' -Recurse -Connection prod).Path (Get-NBSite 'My Network' -Recurse -Connection lab).Path
```

Reference: [Work with several servers](../docs/guides/powershell/several-servers.md)

## Call an endpoint that has no command

```powershell
Get-NBApiEndpoint -Area 'Site Management'
Invoke-NBApi /V1/CMDB/Sites/ChildSites -Query @{ sitePath = 'My Network' }
```

The call is checked against your server's release before it is sent. Reference: [Invoke-NBApi](../docs/reference/Community.NetBrain/Invoke-NBApi.md),
and [The endpoint catalog](../docs/concepts/endpoint-catalog.md).
