<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Work with several servers

Use this when one script reads from one NetBrain server and writes to another, such as production and a lab.

## Named connections

```powershell
$credential = Get-Credential
Connect-NBServer nb-prod.example.com -Credential $credential -Name prod -Tenant 'Initial Tenant' -Domain Production
Connect-NBServer nb-lab.example.com -Credential $credential -Name lab -Tenant 'Initial Tenant' -Domain Lab -NoDefault
Get-NBConnection
```

The first connection stays current because of `-NoDefault`. Any command takes `-Connection` with a name or a
connection object.

## Copy from one to the other

```powershell
Get-NBSite 'My Network' -Recurse -Connection prod |
    Where-Object Type -eq 'Container' |
    ForEach-Object { New-NBSite $_.Path -Container -Connection lab }
```

## Mixed releases

Each connection keeps its own release family, so the same command sends each server its own form of the call.
`Get-NBConnection` shows each one's family.

## Sign out of all

```powershell
Disconnect-NBServer -All
```
