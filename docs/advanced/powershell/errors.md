<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Errors you can act on

Read [Refusals and errors](../../concepts/refusals.md) first: it explains NetBrain's status codes and the kinds the
module sorts them into.

## The error ids

Every error the module writes has an id that says what went wrong, and a matching category:

| Error id | Means | Category |
|---|---|---|
| `NetBrainRefused.<Kind>` | NetBrain refused the call; the kind is Validation, NotFound, AlreadyExists, LoginFailed, InvalidToken, Permission, Busy, NotEnabled, ServerError, or NotSupported for a call your exact release does not document, refused before sending | by kind, such as `PermissionDenied` |
| `NetBrainVersion` | the server's release family lacks the command | `NotImplemented` |
| `NetBrainNotFound` | a name matched nothing | `ObjectNotFound` |
| `NetBrainUnreachable` | the server could not be reached | `ConnectionError` |
| `NetBrainTimeout` | the call or the wait ran out of time | `OperationTimeout` |

A refusal is also written as a warning, so it shows in a transcript even where errors are hidden.

## Catch by kind

With `-ErrorAction Stop`, an error is an exception you can catch. A refusal is a
`Community.NetBrain.NetBrainApiException`, and its `Kind` says which:

```powershell
try {
    New-NBSite 'My Network/US/Branch 12' -ErrorAction Stop
}
catch [Community.NetBrain.NetBrainApiException] {
    switch ($_.Exception.Kind) {
        'AlreadyExists' { Write-Verbose 'The site is there already.' }
        'Permission'    { throw "This account may not create sites: $($_.Exception.StatusDescription)" }
        default         { throw }
    }
}
```

Without `try`, test the id: `$Error[0].FullyQualifiedErrorId` starts with the module's id, such as
`NetBrainRefused.Permission`.

## Retry what is busy

`Busy` means NetBrain is doing other work that blocks the call for now. It is worth a retry after a pause; the other
kinds are not.

```powershell
foreach ($attempt in 1..5) {
    try {
        Start-NBTopologyBuild Layer3 -ErrorAction Stop
        break
    }
    catch [Community.NetBrain.NetBrainApiException] {
        if ($_.Exception.Kind -ne 'Busy' -or $attempt -eq 5) { throw }
        Start-Sleep -Seconds (15 * $attempt)
    }
}
```

## Carry on past one bad item

In a bulk change, let each item fail on its own and collect the failures, rather than stopping at the first:

```powershell
Import-Csv ./racks.csv | ForEach-Object {
    Set-NBDeviceAttribute $_.Hostname rackPosition $_.Rack -ErrorAction SilentlyContinue -ErrorVariable +failed
}
$failed | Select-Object TargetObject, FullyQualifiedErrorId | Export-Csv ./failed.csv -NoTypeInformation
```

`-ErrorVariable +failed` adds each error to `$failed`; its `TargetObject` is the hostname it failed on. For an
unattended job, set `$ErrorActionPreference = 'Stop'` at the top and opt individual commands out like this, as in
[5. Automate](../../learn/powershell/05-automate.md).
