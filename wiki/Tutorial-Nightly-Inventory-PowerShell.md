<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Tutorial: a nightly inventory job in PowerShell

In about 30 minutes you build a script that runs unattended every night. It signs in without a person, exports the
device inventory to CSV, saves each device's configuration, flags devices NetBrain has not discovered for 30 days,
logs what it did, and always signs out.

**Before you start:** the module installed ([Install](../docs/start/install.md)), and the
[PowerShell quickstart](../docs/start/quickstart-powershell.md) done. Lesson 5,
[Automate](../docs/learn/powershell/05-automate.md), explains the ideas this tutorial applies. Nothing here changes
NetBrain.

## 1. Store the credential in a vault

A job that runs at night cannot type a password. Store it once in a SecretManagement vault:

```powershell
Install-Module Microsoft.PowerShell.SecretManagement, Microsoft.PowerShell.SecretStore
Register-SecretVault -Name NetBrain -ModuleName Microsoft.PowerShell.SecretStore -DefaultVault
Set-Secret -Name NetBrainJob -Secret (Get-Credential)
```

On R12 and later, prefer OAuth client credentials (a client id and secret) to a user account: they leave no NetBrain
session behind. With a user account, the script below adds `-SessionPerCommand`, so a killed job leaves no session
open either.

## 2. Connect

Create `Nightly-Inventory.ps1` and start it with the settings and the connection:

```powershell
param(
    [string] $Server = 'netbrain.example.com',
    [string] $Tenant = 'Initial Tenant',
    [string] $Domain = 'Production',
    [string] $Site = 'My Network',
    [string] $OutputPath = "./inventory/$(Get-Date -Format yyyy-MM-dd)"
)

$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force -Path (Join-Path $OutputPath 'configs') | Out-Null
Start-Transcript -Path (Join-Path $OutputPath 'job.log')

Connect-NBServer $Server -Credential (Get-Secret -Name NetBrainJob) -Tenant $Tenant -Domain $Domain -SessionPerCommand
```

`$ErrorActionPreference = 'Stop'` turns NetBrain's refusals into terminating errors, so the job stops at the first
problem instead of writing a half report.

## 3. Export the inventory

Read the devices once, and use them for each output:

```powershell
$devices = Get-NBSite $Site -Recurse | Where-Object Type -eq 'Leaf' | Get-NBSiteDevice
$devices |
    Select-Object Hostname, ManagementIp, Vendor, Model, SoftwareVersion, SerialNumber, Site, LastDiscovered |
    Export-Csv (Join-Path $OutputPath 'devices.csv') -NoTypeInformation
```

## 4. Save the configurations

```powershell
foreach ($device in $devices) {
    $file = Join-Path $OutputPath "configs/$($device.Hostname).cfg"
    (Get-NBDeviceConfiguration $device.Hostname).Configuration | Set-Content $file
}
```

NetBrain answers the configuration from its last benchmark, so this reads NetBrain, not the devices.

## 5. Flag stale devices

```powershell
$cutoff = (Get-Date).AddDays(-30)
$stale = $devices | Where-Object { -not $_.LastDiscovered -or $_.LastDiscovered -lt $cutoff }
$stale | Select-Object Hostname, ManagementIp, LastDiscovered |
    Export-Csv (Join-Path $OutputPath 'stale.csv') -NoTypeInformation
Write-Output "$($devices.Count) devices, $($stale.Count) not discovered in 30 days"
```

## 6. Always sign out

Wrap steps 3 to 5 in `try`, and sign out in `finally`, so a failure still ends the session and the log:

```powershell
try {
    # steps 3, 4 and 5
}
finally {
    Disconnect-NBServer
    Stop-Transcript
}
```

## 7. Schedule it

- **Windows:** Task Scheduler, action `pwsh -NoProfile -File C:\jobs\Nightly-Inventory.ps1`, run whether the user is
  logged on or not, as the account that owns the vault.
- **Linux or macOS:** a cron entry such as `30 2 * * * pwsh -NoProfile -File /opt/jobs/Nightly-Inventory.ps1`.

Run it once by hand first and read `job.log`.

## Where next

- Add a benchmark before the export, so the configurations are fresh: `Start-NBBenchmarkTask 'Nightly core' -Wait`.
  See [Long-running work](../docs/learn/powershell/04-long-running-work.md).
- Handle a refusal by its kind rather than stopping: [Errors you can act on](../docs/advanced/powershell/errors.md).
- More single jobs: [PowerShell recipes](Recipes-PowerShell).
