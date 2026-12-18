<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Community NetBrain

[![CI](https://github.com/schroeder247/community-netbrain/actions/workflows/ci.yml/badge.svg)](https://github.com/schroeder247/community-netbrain/actions/workflows/ci.yml)
[![Docs](https://github.com/schroeder247/community-netbrain/actions/workflows/docs.yml/badge.svg)](https://schroeder247.github.io/community-netbrain/)
[![License: MPL-2.0](https://img.shields.io/badge/license-MPL--2.0-blue.svg)](LICENSE)
[![Status: alpha](https://img.shields.io/badge/status-alpha-orange.svg)](#status)

A .NET SDK and a PowerShell module for the NetBrain REST API, from NetBrain 7.1 to R13. One client works with every
release: it asks the server which release it runs and sends each call in that release's form.

**[Documentation](https://schroeder247.github.io/community-netbrain/)** ·
[PowerShell quickstart](docs/start/quickstart-powershell.md) ·
[.NET quickstart](docs/start/quickstart-dotnet.md) ·
[Install](docs/start/install.md) ·
[Cmdlet reference](docs/reference/Community.NetBrain/Community.NetBrain.md) ·
[API reference](https://schroeder247.github.io/community-netbrain/api/Community.NetBrain.html) ·
[Wiki](https://github.com/schroeder247/community-netbrain/wiki) ·
[Changelog](CHANGELOG.md)

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a trademark of
NetBrain Technologies, Inc.

> [!WARNING]
> **No warranty. Use at your own risk.** This software is provided "AS IS". The author **cannot be held liable** for any
> operational impact, data loss or system damage that may result from its use, including changed or deleted devices,
> sites, maps, discovery settings or credentials, locked-out accounts, or leaked credentials. **Test in a
> non-production environment first.** See the [Disclaimer of Warranty](docs/LEGAL.md#disclaimer-of-warranty) and the
> full [LICENSE](LICENSE).

## Why Community NetBrain

- **Typed for every release.** A service per NetBrain release family, each derived from the one before, so the type
  you hold says what your server can do. A call your release lacks is refused before it is sent, naming the release
  that added it.
- **Filtered by NetBrain.** LINQ and `-Filter` become NetBrain's own filters, and results stream a page at a time.
- **Fluent and idiomatic.** Builders and immutable queries in C#, following the .NET Framework Design Guidelines;
  `Verb-NBNoun` commands with pipeline binding, `-WhatIf` and help with examples in PowerShell.
- **Careful with sessions and secrets.** One sign-in per client however many calls run at once, signed out on dispose;
  passwords only as `SecureString` or `PSCredential`; tokens and bodies never logged.
- **Complete.** Every endpoint NetBrain documents for your release is reachable, typed or through `SendAsync` and
  `Invoke-NBApi`, checked against an embedded endpoint catalog.

## Quickstart

### PowerShell

```powershell
Connect-NBServer netbrain.example.com -Credential (Get-Credential) -Tenant 'Initial Tenant' -Domain Production
Get-NBDevice -Filter @{ vendor = 'Cisco' } | Get-NBDeviceConnectedSwitchPort
Get-NBDiscoveryTask 'Nightly*' | Start-NBDiscoveryTask -Wait
Get-NBSite 'My Network/HQ' -Recurse | Get-NBSiteDevice
Start-NBPathCalculation -Source 10.1.1.10 -Destination 10.2.2.20 -Wait
Invoke-NBApi /V1/CMDB/Sites/ChildSites -Query @{ sitePath = 'My Network' }
Disconnect-NBServer
```

Every command has help with examples: `Get-Help Get-NBDevice -Examples`. The
[PowerShell quickstart](docs/start/quickstart-powershell.md) walks through a first session in five minutes.

### C#

```csharp
await using NetBrainClient client = NetBrainClient.CreateBuilder()
    .WithEndpoint("netbrain.example.com")
    .WithLogin(userName, password)
    .WithDomain("Initial Tenant", "Production")
    .UseLogging(loggerFactory)
    .Build();

NetBrainService netbrain = await client.GetServiceAsync();

// NetBrain filters; nothing is fetched to be thrown away. Paging stops when you stop reading.
await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco" && d.Site == "My Network/HQ"))
    Console.WriteLine($"{device.Hostname} {device.ManagementIp}");

// Wait for the run you started.
IReadOnlyList<NetBrainDiscoveryResult> found = await netbrain.Discovery.RunAndWaitAsync("Nightly core");

// R12 and later only, checked by type.
NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>();
var neighbors = await r12.Topology.GetNeighborsAsync(["core1"]);
```

The [.NET quickstart](docs/start/quickstart-dotnet.md) builds a first console application in five minutes.

### Install

The packages are not yet on NuGet or the PowerShell Gallery. Build from source with the .NET 11 SDK:

```bash
git clone https://github.com/schroeder247/community-netbrain.git
cd community-netbrain
dotnet build NetBrain.slnx --configuration Release
```

[Install](docs/start/install.md) shows how to put the module on your `PSModulePath` and the SDK in a local package
source. You need .NET 10 or .NET 11 for the SDK, PowerShell 7.6 or later for the module, and a NetBrain server from 7.1
to R13.

## Documentation

The [documentation site](https://schroeder247.github.io/community-netbrain/) runs from easy to advanced, with a track
for PowerShell administrators and one for C# developers that link to each other at every step:

| Step | PowerShell | .NET |
|---|---|---|
| Start in five minutes | [Quickstart](docs/start/quickstart-powershell.md) | [Quickstart](docs/start/quickstart-dotnet.md) |
| Learn, in five lessons | [Learning path](docs/learn/powershell/index.md) | [Learning path](docs/learn/dotnet/index.md) |
| Do one task | [How-to guides](docs/guides/powershell/index.md) | [How-to guides](docs/guides/dotnet/index.md) |
| Understand how it works | [Concepts](docs/concepts/index.md) | [Concepts](docs/concepts/index.md) |
| Go further | [Advanced PowerShell](docs/advanced/powershell/index.md) | [Advanced .NET](docs/advanced/dotnet/index.md) |
| Look it up | [Cmdlet reference](docs/reference/Community.NetBrain/Community.NetBrain.md) | [API reference](https://schroeder247.github.io/community-netbrain/api/Community.NetBrain.html) |

Coming from the earlier `NetBrain.Api` module? See [Migrating](docs/MIGRATING.md). Something not working? See
[Troubleshooting](docs/start/troubleshooting.md).

## What it covers

| Area | What you can do |
|---|---|
| Inventory | List and filter devices, interfaces and modules; read and set attributes and configurations; manage device groups and sites, with site changes inside a transaction that is always committed or discarded |
| Device access | Manage shared device settings, network settings and credentials, jump boxes and SSH keys; tune device access and read each check's result |
| Discovery and analysis | Run discovery, topology builds, benchmarks and path calculations, and wait for the run you started; read neighbors and the One-IP table |
| Maps and automation | Export and delete maps; trigger diagnoses; TAF (R10.1+), TAF Lite (R12+), manual ADTs and AAM applications (R12.1+); NetBrain Download libraries, assessments and plugins (R13) |
| Events and change | Read and act on Event Console events; tie Change Management runbooks to ITSM tickets; create and run change tasks (R12.3+) |
| Administration | Users, roles, device access policies, external authentication (R12.3+), tenants, domains, licences, API servers and cloud accounts, network definitions and data center fail-over (R12+) |
| Everything else | Call any documented endpoint of your release, checked against the embedded catalog before it is sent |

[Endpoints by release](docs/api-versions.md) shows what each NetBrain release documents, endpoint by endpoint, and
[SDK coverage](docs/sdk-coverage.md) which of those have a typed method and a command.

## Release families

NetBrain's REST API had one breaking release (R10.1); every release since only adds endpoints. The SDK has a service
per family, each derived from the one before:

| Service | NetBrain releases |
|---|---|
| `NetBrainService` | every release: the core every family shares |
| `NetBrainV8Service` | 7.1 to R10.0a |
| `NetBrainR11Service` | R10.1 to R11.1b |
| `NetBrainR12Service` | R12 to R12.3a |
| `NetBrainR13Service` | R13 |

The client asks the server which release it runs, or you pin a family. [Release families](docs/concepts/release-families.md)
explains how to write code and scripts that work across them.

## Status

Alpha (0.1.0-alpha.1). The API may change between alpha releases; [CHANGELOG.md](CHANGELOG.md) lists every change.
NetBrain's own API documentation has many defects: [docs/upstream-defects.md](docs/upstream-defects.md) lists each and
how the SDK works around it.

## Contributing

Contributions are welcome. [CONTRIBUTING.md](CONTRIBUTING.md) covers the build gates and how to support a new NetBrain
release, and [docs/adr](docs/adr/README.md) records the design decisions and why. Please follow the
[Code of Conduct](CODE_OF_CONDUCT.md), and report security issues privately as [SECURITY.md](SECURITY.md) describes.

## License

[MPL-2.0](LICENSE). NetBrain's documentation is not part of this repository: it carries no licence, so the tooling
fetches it at pinned commits and keeps only facts (methods, paths, field names). See [docs/LEGAL.md](docs/LEGAL.md).
