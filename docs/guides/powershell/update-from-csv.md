<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Update many devices from a CSV file

Use this when a spreadsheet holds what NetBrain should know: an asset tag per device, a contact per site, a front
server per device.

## Device attributes

A file with a `Hostname` column and a column per attribute:

```text
Hostname,assetTag,contact
core1,A-10023,NOC
core2,A-10024,NOC
```

Preview, then apply:

```powershell
$rows = Import-Csv ./devices.csv
foreach ($row in $rows) {
    Set-NBDeviceAttribute $row.Hostname assetTag $row.assetTag -WhatIf
}
foreach ($row in $rows) {
    Set-NBDeviceAttribute $row.Hostname assetTag $row.assetTag
    Set-NBDeviceAttribute $row.Hostname contact $row.contact
}
```

An attribute NetBrain does not have yet is added first with `New-NBDeviceAttributeDefinition`.

## Site properties

`Set-NBSiteProperty` takes each column by name, so a file whose columns are its parameter names pipes straight in:

```text
Path,Region,Location,ContactName,Phone,Email
My Network/US/HQ,East,New York,Pat Lee,+1 555 0100,noc@example.com
My Network/US/Austin,Central,Austin,Sam Kim,+1 555 0101,noc@example.com
```

```powershell
Import-Csv ./sites.csv | Set-NBSiteProperty -WhatIf
Import-Csv ./sites.csv | Set-NBSiteProperty
```

All the sites of one command change in one site transaction, committed together or not at all.

## Device settings

Commands that change how NetBrain reaches a device take devices from the pipeline:

```powershell
Import-Csv ./front-servers.csv | ForEach-Object {
    Set-NBDeviceBasicSetting $_.Hostname -FrontServer $_.FrontServer -FrontServerLocked
}
```

## Check the result

```powershell
Import-Csv ./devices.csv | ForEach-Object { Get-NBDeviceAttribute $_.Hostname -Name assetTag }
```
