<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Community NetBrain

[![CI](https://github.com/schroeder247/community-netbrain/actions/workflows/ci.yml/badge.svg)](https://github.com/schroeder247/community-netbrain/actions/workflows/ci.yml)
[![Docs](https://github.com/schroeder247/community-netbrain/actions/workflows/docs.yml/badge.svg)](https://github.com/schroeder247/community-netbrain/actions/workflows/docs.yml)
[![License: MPL-2.0](https://img.shields.io/badge/license-MPL--2.0-blue.svg)](LICENSE)
[![Status: alpha](https://img.shields.io/badge/status-alpha-orange.svg)](#getting-started)

A C# SDK and a PowerShell module for the NetBrain REST API, with one service per NetBrain release family (8.x, R11,
R12, R13) built on a shared core.

Use it to:

- list and filter devices with LINQ that NetBrain itself evaluates, a page at a time;
- read and set device, interface and module attributes and configurations, and manage device groups;
- read and change the settings NetBrain reaches devices with: front server, locks, CLI, SNMP and API servers;
- manage the network settings discovery uses: Telnet/SSH and privilege logins, SNMP credentials, jump boxes, SSH keys;
- tune device access: have NetBrain try reaching devices with those settings, and read how each check went;
- change sites inside a site transaction that is always committed or discarded;
- run discovery, topology builds, benchmarks and path calculations, and wait for the run you started, not the previous one;
- export and delete maps, and trigger diagnoses with a typed map per mode;
- read, acknowledge, close and delete Event Console events, and hand NetBrain third-party tickets as events;
- trigger diagnoses from third-party events with TAF (R10.1+), follow them to their results and AI summary, and read
  the incidents they made;
- run ADT views' Network Intents through TAF Lite (R12+), read their results and rows, and save zipped results;
- create and fill manual ADTs (R12.1+): columns, rows matched and updated by condition, locks;
- manage AAM applications and their paths (R12.1+), import paths from CSV and read the verification report;
- manage API servers: their credentials, AWS and Azure accounts, and cloud instances' discovered data;
- manage Network Definitions, data center fail-over, front servers and their controllers (R12+);
- install NetBrain Download libraries, generate golden assessment assets, and write, run and schedule plugins (R13);
- browse and download NetBrain's files, export Change Analysis reports, read the audit log and search devices by name;
- tie Change Management runbooks to ITSM tickets, pass on approvals and schedule them; on R12.3 and later, create a
  change task with its scripts and template variables, run it and wait for each node's outcome;
- manage users, roles, device access policies and (R12.3+) external authentication;
- create, change and delete tenants and domains in the licence form each release takes, give users access to them, read
  licences and their usage, and share automation resources between tenants;
- read topology: neighbors by topology type and the One-IP table, on every release that documents them;
- call **every documented endpoint** of your server's release, typed or not, with a version check before it is sent.

This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a trademark of
NetBrain Technologies, Inc.

> [!WARNING]
> **No warranty. Use at your own risk.** This software is provided "AS IS". The author **cannot be held liable** for any
> operational impact, data loss or system damage that may result from its use, including changed or deleted devices,
> sites, maps, discovery settings or credentials, locked-out accounts, or leaked credentials. **Test in a
> non-production environment first.** Status: alpha (0.1.0-alpha.1). See the
> [Disclaimer of Warranty](docs/LEGAL.md#disclaimer-of-warranty) and the full [LICENSE](LICENSE).

## Getting started

### Prerequisites

- .NET 10 or .NET 11 for the SDK; PowerShell 7.6 or later for the module.
- A NetBrain server (7.1 through R13) and a NetBrain user, a Token User token (R12+) or OAuth client credentials (R12+).

### Build

```bash
dotnet build NetBrain.slnx
```

The module is the build folder `src/NetBrain.PowerShell/bin/<configuration>/net10.0/`:

```powershell
Import-Module ./src/NetBrain.PowerShell/bin/Debug/net10.0/Community.NetBrain.psd1
```

## Documentation

The documentation site has a learning path for PowerShell administrators and one for C# developers, how-to guides,
the cmdlet and API references, and how it all works. Build it with `dotnet tool restore` and
`dotnet docfx docfx.json --serve`; its pages are in `docs/`, starting from [index.md](index.md).

## Key concepts

**Service families.** NetBrain's REST API had one breaking release (R10.1); every release since only adds endpoints.
The SDK has a service per family, each derived from the one before:

| Service | NetBrain releases | Adds |
|---|---|---|
| `NetBrainService` (core) | all | devices, interfaces, modules, device groups, shared device settings, network settings (add, change, delete), device access tuning, sites, discovery, topology builds, neighbors and the One-IP table, benchmarks, paths, maps, triggers, users, roles, device access, tenants and domains, Change Management, the Event Console and event-driven triggers, file downloads, Change Analysis, audit logs, API servers |
| `NetBrainV8Service` | 7.1 – R10.0a | the 8.x form of what R10.1 changed: group devices, Calculate Path's flat body, benchmark and attribute shapes, tenants and domains licensed by node count, the system's licence nodes per tenant and domain |
| `NetBrainR11Service` | R10.1 – R11.1b | base of the modern line: site properties and dynamic search, path state and Path Browser, benchmark results, AD/LDAP user sync, network settings listed with their devices, licence templates, the system licence, automation resource sharing, Triggered Automation (TAF) and incident reports |
| `NetBrainR12Service` | R12 – R12.3a | OAuth and Token User sign-in, neighbors without shared links, device data tables, domain licence usage, TAF Lite, search, every network setting at once and CLI password changes; ADT manual tables and AAM (R12.1); external authentication, Change Management tasks, network definitions and data center operation (R12.3) |
| `NetBrainR13Service` | R13 | NetBrain Download libraries, the GES Assessment Library, plugins and their schedules, benchmark tasks that retrieve built-in live data and run Analysis Plugins |

The client asks the server which release it runs, or you pin a family. [docs/api-versions.md](docs/api-versions.md) shows
what each release documents, endpoint by endpoint.

**Sessions.** One sign-in per client however many calls run at once; the working tenant and domain are applied before
any call uses a new token; an ended session is signed in again once. `DisposeAsync`, `Disconnect-NBServer`,
`Remove-Module` and PowerShell's exit sign out. For unattended jobs, `Connect-NBServer -SessionPerCommand` signs in and
out around each command, and OAuth client credentials (R12+) leave no session at all ([ADR 0005](docs/adr/0005-sessions.md)).

**Everything else.** Endpoints without a typed method are reachable with `NetBrainService.SendAsync` and
`Invoke-NBApi`, checked against the embedded endpoint catalog first.

## Examples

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

### PowerShell

```powershell
Connect-NBServer netbrain.example.com -Credential (Get-Credential) -Tenant 'Initial Tenant' -Domain Production
Get-NBDevice -Filter @{ vendor = 'Cisco' } | Get-NBDeviceConnectedSwitchPort
Get-NBDiscoveryTask 'Nightly*' | Start-NBDiscoveryTask -Wait
Get-NBSite 'My Network/HQ' -Recurse | Get-NBSiteDevice
New-NBDomain -Tenant 'Initial Tenant' -Name Lab -Module @{ Foundation = 50 }
Add-NBDomainUser alice, bob -Domain Lab -Role Engineer
Start-NBPathCalculation -Source 10.1.1.10 -Destination 10.2.2.20 -Wait
Get-NBApiEndpoint -Area 'Site Management'
Invoke-NBApi /V1/CMDB/Sites/ChildSites -Query @{ sitePath = 'My Network' }
Disconnect-NBServer
```

Every command has help with examples, `Get-Help Get-NBDevice -Examples`, and `Get-Help about_Community.NetBrain`
explains connecting, release families and Invoke-NBApi; the same pages are the
[command reference](docs/reference/Community.NetBrain/Community.NetBrain.md).

Coming from the earlier `NetBrain.Api` module: [docs/MIGRATING.md](docs/MIGRATING.md).

## Troubleshooting

- `-Verbose` shows each sign-in; `-Debug` shows every call by endpoint; a refusal is a warning as well as an error.
  Tokens, passwords and request bodies are never logged; [docs/reference/log-events.md](docs/reference/log-events.md)
  lists every event by id.
- A refusal carries NetBrain's status code and its kind (`NotFound`, `Permission`, `InvalidToken`, …), whether NetBrain
  answered with HTTP 200 or an HTTP error: its documentation never says which it will be.
- NetBrain's own documentation has many defects; [docs/upstream-defects.md](docs/upstream-defects.md) lists them and
  how the SDK works around each.

## Next steps

- [docs/adr](docs/adr/README.md): the decisions and why.
- [CONTRIBUTING.md](CONTRIBUTING.md): build gates, and how to move to a new NetBrain release.

## License

[MPL-2.0](LICENSE). NetBrain's documentation is not part of this repository: it carries no licence, so the tooling
fetches it at pinned commits and keeps only facts (methods, paths, field names). See [docs/LEGAL.md](docs/LEGAL.md).

Contributions are welcome: see [CONTRIBUTING.md](CONTRIBUTING.md) and the [Code of Conduct](CODE_OF_CONDUCT.md). Report
security issues privately, as [SECURITY.md](SECURITY.md) describes.
