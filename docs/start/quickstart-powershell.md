<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Quickstart: PowerShell

In five minutes you connect to NetBrain, read devices, preview a change and sign out. Nothing in this quickstart
changes your server.

> [!NOTE]
> Writing C# instead? See the [.NET quickstart](quickstart-dotnet.md).

## Before you start

- PowerShell 7.6 or later, and the module installed as [Install](install.md) describes.
- A NetBrain server and an account that can read devices. A lab server is best.

## 1. Connect

```powershell
Import-Module Community.NetBrain
Connect-NBServer netbrain.example.com -Credential (Get-Credential) -Tenant 'Initial Tenant' -Domain Production
```

`Connect-NBServer` signs in, asks the server which NetBrain release it runs, and keeps the connection for every later
command. A lab server with a self-signed certificate needs `-SkipCertificateCheck`; never use it in production.

## 2. See what you connected to

```powershell
Get-NBConnection -Current
Get-NBProductVersion
```

The connection shows the server, the account and the **release family**: `V8`, `R11`, `R12` or `R13`. The module
sends each call in the form your release expects, and a command your release lacks says which release it needs.

## 3. Read devices

```powershell
Get-NBDevice -Filter @{ vendor = 'Cisco' } | Select-Object -First 10
Get-NBDevice core1 | Format-List *
Get-NBInterface core1
```

`-Filter` is evaluated by NetBrain, so only matching devices come back, and results stream a page at a time:
`Select-Object -First 10` stops reading after ten.

## 4. Preview a change

```powershell
New-NBDeviceGroup 'Quickstart' -WhatIf
```

Every command that changes NetBrain supports `-WhatIf`, which shows what would happen without doing it, and
`-Confirm`. Commands that delete or change many objects ask before they act.

## 5. Find the next command

```powershell
Get-Command -Module Community.NetBrain -Noun NBSite*
Get-Help Get-NBSite -Examples
```

Every command has help with examples, and `Get-Help about_Community.NetBrain` explains the ideas the module is built on.

## 6. Sign out

```powershell
Disconnect-NBServer
```

The module also signs out when you remove it or close PowerShell, so no NetBrain session is left behind.

## Next steps

- [Learn PowerShell with NetBrain](../learn/powershell/index.md): five lessons, from a first connection to scheduled scripts.
- [How-to guides](../guides/powershell/index.md): one task, start to finish.
- [Cmdlet reference](../reference/Community.NetBrain/Community.NetBrain.md): every command, with examples.
- The [wiki](https://github.com/schroeder247/community-netbrain/wiki): learning paths, tutorials, recipes, the FAQ and [troubleshooting](https://github.com/schroeder247/community-netbrain/wiki/Troubleshooting).
