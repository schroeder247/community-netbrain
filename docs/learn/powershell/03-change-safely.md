<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 3. Change things safely

In this lesson you preview a change before making it, make it, give NetBrain secrets without exposing them, and read
what NetBrain says when it refuses. Use a lab domain.

> [!NOTE]
> Writing C# instead? The same lesson for the SDK is [3. Changes and refusals](../dotnet/03-changes-and-refusals.md).
> The ideas behind this lesson: [Refusals and errors](../../concepts/refusals.md), [Secrets and logs](../../concepts/secrets-and-logs.md).

## Preview, then change

Every command that changes NetBrain supports `-WhatIf`, which shows what it would do and does nothing:

```powershell
New-NBDeviceGroup 'Core routers' -WhatIf
New-NBDeviceGroup 'Core routers' -Type Shared -Description 'Backbone'
```

Commands that delete, or that change much at once, ask before they act. `-Confirm:$false` skips the question in a
script; use it only once `-WhatIf` showed you the change.

```powershell
$group = Get-NBDeviceGroup -Name 'Core routers'
Get-NBDevice -Filter @{ model = 'ASR1002-X' } | Add-NBDeviceGroupMember -Group $group.Id
Remove-NBDeviceGroup $group.Id -WhatIf
```

## Sites

```powershell
New-NBSite 'My Network/Lab' -Container
New-NBSite 'My Network/Lab/Rack 1'
Add-NBSiteDevice 'My Network/Lab/Rack 1' lab-sw1, lab-sw2 -Rebuild
```

## Secrets

Passwords, community strings and keys are taken only as a `PSCredential` or a `SecureString`, so they never
appear on screen, in your history or in a log:

```powershell
New-NBNetworkSetting TelnetLogin lab-ssh -Credential (Get-Credential)
Set-NBDeviceSnmpSetting lab-sw1 -Version 2 -ReadCommunity (Read-Host 'Community' -AsSecureString)
```

## When NetBrain says no

A refusal is an ordinary PowerShell error. Its id names the kind, such as `NetBrainRefused.Permission`,
`NetBrainRefused.AlreadyExists` or `NetBrainRefused.NotFound`, and its exception carries NetBrain's own status code:

```powershell
try {
    New-NBSite 'My Network/Lab' -Container -ErrorAction Stop
}
catch {
    $_.FullyQualifiedErrorId
    $_.Exception.StatusCode
}
```

`-ErrorAction Stop` turns the error into one `try` catches; without it, the command reports the error and
the script goes on.

## Exercises

1. Create a device group with `-WhatIf`, then for real, and add two lab devices to it.
2. Create the same site twice and read the second error's id and status code.
3. Add a Telnet/SSH login, then delete it.
4. Remove your group, answering the confirmation prompt.

## Check yourself

<details><summary>What does <code>-WhatIf</code> send to NetBrain?</summary>

Only what it needs to read: a command may look up the name you gave, but it sends no change.
</details>

<details><summary>Why does <code>-ReadCommunity</code> take a SecureString and not a string?</summary>

So the community string never appears in plain text on screen, in your command history or in a transcript; the module
also never writes it to output or logs.
</details>

<details><summary>Exercise 2: which error id do you expect?</summary>

`NetBrainRefused.AlreadyExists`, with NetBrain's status code 791007.
</details>

Next: [4. Long-running work](04-long-running-work.md).
