<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# about_Community.NetBrain

## SYNOPSIS

How the Community.NetBrain module connects to NetBrain, which commands work on which NetBrain release, and how to
reach the endpoints it has no command for.

## LONG DESCRIPTION

Community.NetBrain manages NetBrain from PowerShell 7.6 or later: devices, sites, paths, discovery, users and roles,
tenants and domains, automation and the rest of NetBrain's REST API, from release 7.1 to R13. Each command signs in
for you, checks that your server's release has what it asks for, and writes objects you can sort, filter and pipe.

### Connecting

`Connect-NBServer` signs in and makes the connection current: later commands use it without being told.

```powershell
Connect-NBServer netbrain.example.com -Credential (Get-Credential) `
    -Tenant 'Initial Tenant' -Domain Production
```

On R12 and later, a Token User token (`-TokenUser`) or OAuth client credentials (`-ClientCredential`) sign in
without a password. An external user names its authentication server with `-AuthenticationServer`.

A connection keeps one NetBrain session for every command, and signs out on `Disconnect-NBServer`, on
`Remove-Module` and when PowerShell exits. For a scheduled job, `-SessionPerCommand` signs in and out around each
command, so no session outlives it; OAuth client credentials leave no session at all.

`Set-NBDomain` moves a connection to another tenant or domain. `Get-NBConnection` lists this session's connections;
`-Connection` (or `-Session`) on any command uses another than the current one, by object or name.

### Release families

NetBrain changed its API once, at R10.1, and every release since adds to it. The module asks your server which
release it runs and uses the commands' forms for that release. A command your release lacks stops with an error
naming the release it needs: its help says, in its synopsis, the first release that has it, such as "(R12.3 and
later)". `Get-NBProductVersion` shows what your server reports.

### Endpoints without a command

`Get-NBApiEndpoint` lists every endpoint NetBrain documents and the releases that document each. `Invoke-NBApi`
calls any of them and writes the reply as objects; it refuses a call your server's release does not document.

```powershell
Get-NBApiEndpoint -Area 'Site Management'
Invoke-NBApi /V1/CMDB/Sites/ChildSites `
    -Query @{ sitePath = 'My Network' }
```

### Pipelines, paging and waiting

Commands that list stream their results as NetBrain pages them, so `Select-Object -First 10` stops after ten. Most
commands take their subject from the pipeline, by value or by property name: `Get-NBSite 'My Network/HQ' -Recurse |
Get-NBSiteDevice`. Commands that start long work (discovery, benchmarks, path calculations, installs) return at once
with the task, or follow it to the end with `-Wait`, bounded by `-Timeout` (a duration such as `2h`).

### Changes, secrets and output

Every command that changes NetBrain supports `-WhatIf` and `-Confirm`. A parameter that takes a record, such as a
benchmark task's `-PluginStage` or a tenant's `-License`, takes a hashtable of its properties, nested lists included:
`-PluginStage @{ ExecutionPoint = 'AfterBenchmark'; Plugins = @(@{ Path = 'Shared/Check' }) }`. Addresses, MACs,
site paths and times of day are typed as text (`10.0.0.1`, `My Network/HQ`, `'08:00'`). Passwords, community strings,
keys and tokens are taken only as a `PSCredential` or `SecureString`, and never printed or logged. Each record has a default view of
the columns an administrator scans for; `Format-List *` shows every property, ids included.

### Troubleshooting

`-Verbose` shows each sign-in, and `-Debug` every call by endpoint, without tokens, passwords or bodies. A refusal is
written as a warning and an error, which carries NetBrain's status code and its kind, such as `NotFound`, `Permission`
or `InvalidToken`.
NetBrain's documentation has many defects; the project's upstream defects report lists them and how the module works
around each.

### License, warranty and trademark

Community.NetBrain is open-source software under the Mozilla Public License 2.0; the module folder carries the
`LICENSE` and `THIRD-PARTY-NOTICES.md`, the licences and notices of the assemblies it ships. It is provided "as is",
without warranty of any kind: use it at your own risk. Commands that create, change, delete or start work act on the
NetBrain server you are connected to, and through its tasks on your network devices: try a script against a lab or a
non-production domain first, with `-WhatIf`.

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain, Qapp and Smart CLI are trademarks or registered trademarks of NetBrain Technologies, Inc.

## SEE ALSO

- [Connect-NBServer](Community.NetBrain/Connect-NBServer.md)
- [Get-NBApiEndpoint](Community.NetBrain/Get-NBApiEndpoint.md)
- [Invoke-NBApi](Community.NetBrain/Invoke-NBApi.md)
- [The Community.NetBrain command reference](Community.NetBrain/Community.NetBrain.md)
