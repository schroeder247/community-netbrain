<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Output and help

These two are about the PowerShell module.

**Output.** Each record has a default view of the columns an administrator scans for, never ids or secrets.
Everything else stays on the object: `Format-List *` shows it, and `Select-Object` and `Export-Csv` reach it.
([ADR 0006](../adr/0006-powershell-views.md))

**Help.** Every command has help with examples, and every example is checked at each build against the module as
built: each command, parameter and position must bind. The same pages are the
[cmdlet reference](../reference/Community.NetBrain/Community.NetBrain.md), and `Get-Help` shows them offline.
([ADR 0007](../adr/0007-cmdlet-help.md))

```powershell
Get-Help Get-NBDevice -Examples
```

The C# on this site is held to the same standard: every sample is compiled with the SDK in the project's build, and
the API reference is written from the SDK's own doc comments.
