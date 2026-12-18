<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Community NetBrain

[![CI](https://github.com/schroeder247/community-netbrain/actions/workflows/ci.yml/badge.svg)](https://github.com/schroeder247/community-netbrain/actions/workflows/ci.yml)
[![Docs](https://github.com/schroeder247/community-netbrain/actions/workflows/docs.yml/badge.svg)](https://schroeder247.github.io/community-netbrain/)
[![License: MPL-2.0](https://img.shields.io/badge/license-MPL--2.0-blue.svg)](LICENSE)
[![Status: alpha](https://img.shields.io/badge/status-alpha-orange.svg)](#status)

A PowerShell module and a .NET SDK for the NetBrain REST API, from NetBrain 7.1 to R13. One client works with every
release: it asks the server which release it runs and sends each call in that release's form. Filters run on the
NetBrain server, results stream a page at a time, and every documented endpoint is reachable.

**[Documentation](https://schroeder247.github.io/community-netbrain/)** · **[Wiki](https://github.com/schroeder247/community-netbrain/wiki)** · [Changelog](CHANGELOG.md)

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a trademark of
NetBrain Technologies, Inc.

> [!WARNING]
> **No warranty. Use at your own risk.** This software is provided "AS IS". The author **cannot be held liable** for any
> operational impact, data loss or system damage that may result from its use, including changed or deleted devices,
> sites, maps, discovery settings or credentials, locked-out accounts, or leaked credentials. **Test in a
> non-production environment first.** See the [Disclaimer of Warranty](docs/LEGAL.md#disclaimer-of-warranty) and the
> full [LICENSE](LICENSE).

## Install

The packages are not on NuGet or the PowerShell Gallery yet, so build them from source. You need the .NET 11 SDK to
build, PowerShell 7.6 or later for the module, and .NET 10 or 11 for applications that use the SDK.

```bash
git clone https://github.com/schroeder247/community-netbrain.git
cd community-netbrain
dotnet build NetBrain.slnx --configuration Release
```

The module is then in `src/NetBrain.PowerShell/bin/Release/net10.0/`. [Install](docs/start/install.md) shows how to
put it on your `PSModulePath`, and how to pack the SDK into a local package source.

## Start in one minute

### PowerShell

```powershell
Import-Module ./src/NetBrain.PowerShell/bin/Release/net10.0/Community.NetBrain.psd1
Connect-NBServer netbrain.example.com -Credential (Get-Credential) -Tenant 'Initial Tenant' -Domain Production
Get-NBDevice -Filter @{ vendor = 'Cisco' } | Select-Object -First 10
Disconnect-NBServer
```

### C#

```csharp
await using NetBrainClient client = NetBrainClient.CreateBuilder()
    .WithEndpoint("netbrain.example.com")
    .WithLogin(userName, password)
    .WithDomain("Initial Tenant", "Production")
    .Build();

// Asks the server which release it runs and answers that release's service.
NetBrainService netbrain = await client.GetServiceAsync();

// NetBrain filters; pages are fetched only as the loop reads them.
await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco"))
    Console.WriteLine($"{device.Hostname} {device.ManagementIp}");
```

## Where to go next

| To | Go to |
|---|---|
| Take a five-minute guided tour | [PowerShell quickstart](docs/start/quickstart-powershell.md) · [.NET quickstart](docs/start/quickstart-dotnet.md) |
| Know what to read, in which order | [Learning paths](https://github.com/schroeder247/community-netbrain/wiki/Learning-Paths) (wiki) |
| Get one job done | [PowerShell recipes](https://github.com/schroeder247/community-netbrain/wiki/Recipes-PowerShell) · [.NET recipes](https://github.com/schroeder247/community-netbrain/wiki/Recipes-dotnet) (wiki) |
| Fix a problem | [Troubleshooting](https://github.com/schroeder247/community-netbrain/wiki/Troubleshooting) · [FAQ](https://github.com/schroeder247/community-netbrain/wiki/FAQ) (wiki) |
| Read the complete guide and reference | [Documentation site](https://schroeder247.github.io/community-netbrain/) |
| Move from the earlier `NetBrain.Api` module | [Migrating](docs/MIGRATING.md) |

## Status

Alpha (0.1.0-alpha.1): the API may change between alpha releases, and [CHANGELOG.md](CHANGELOG.md) lists every change.

## Contributing and license

Contributions are welcome: see [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md), and
report security issues privately as [SECURITY.md](SECURITY.md) describes.

[MPL-2.0](LICENSE). NetBrain's documentation is not part of this repository: the tooling fetches it at pinned commits
and keeps only facts (methods, paths, field names). See [docs/LEGAL.md](docs/LEGAL.md).
