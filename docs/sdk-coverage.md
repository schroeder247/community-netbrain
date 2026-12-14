<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->

# SDK coverage of the NetBrain REST API

This page answers how much of each release's REST API you can call with a typed method instead of `SendAsync` or
`Invoke-NBApi`, which parts are tested, and what is still missing. It closes with the plan for multi-version support.

The endpoint-by-endpoint table is [sdk-coverage.csv](sdk-coverage.csv), with one row per documented endpoint and one
column per service family. Each cell is `typed`, `untyped` or empty when the family does not document the endpoint.
`tools/sdk-coverage.py` writes it from the catalog (`schema/netbrain-api.json`) and the SDK's source. The figures
below are from 2026-12-14. Every pin in `tools/netbrain-sources.lock` was still the head of its NetBrain repository
that day, and `tools/regenerate-catalog.sh --check` passed.

```bash
python3 -I tools/sdk-coverage.py            # rewrite docs/sdk-coverage.csv
python3 -I tools/sdk-coverage.py --summary  # totals, and every endpoint a family documents without a typed method
python3 -I tools/sdk-coverage.py --check    # fail when the CSV is out of date
```

The script reads the source statically. A request built from constants and literals counts, and so does an endpoint
named in a doc comment (`<c>GET /V1/...</c>`). A path held in a variable counts for each path its file spells out. An
area client's endpoints count for every service family that exposes the client, through overrides and inheritance.
An endpoint counts as tested when a test's fake server answers it.

## At a glance

| | V8 (7.1 – R10.0a) | R11 (R10.1 – R11.1b) | R12 (R12 – R12.3a) | R13 |
|---|--:|--:|--:|--:|
| Endpoints the family documents | 136 | 173 | 228 | 245 |
| Typed | **136** | **173** | **228** | **245** |
| Untyped | 0 | 0 | 0 | 0 |

- **247 of 258** distinct endpoints are answered by a test. The other 11 are listed [below](#endpoints-no-test-calls).
- **264 of 272** public area-client methods have a cmdlet that calls them. The other 8 are listed
  [below](#sdk-methods-without-a-cmdlet).
- **No release removed an endpoint after R10.1**, so the inheritance chain in
  [ADR 0002](adr/0002-version-services.md) still holds: core → R11 → R12 → R13, with V8 branching from the core.

## What is missing

### Endpoints without a typed method

None. Every endpoint each family documents has a typed method. The last two gaps, neighbors and the One-IP table on
V8 and R11, closed when both moved to `NetBrainTopologyClient` (step 1 of the plan below).

One more endpoint shows as typed through an alias. R11.1b documents `GET /V1/CM/Tasks/ScheduledTask` under a heading
that its own examples don't call. The SDK calls `/V1/CM/Tasks/ScheduleTask`, as those examples do, and retries
`/V1/CMDB/CM/Tasks/ScheduledTask` on HTTP 404 (NB-API-071). `ALIASES` in the script records this.

### Fields the SDK does not model

Typed endpoints can still miss fields: some that NetBrain documents have no property. A one-off
comparison checked every request and reply field on the pinned pages (V8.03, R11.1b, R12.3a, R13) with the SDK's source.
Placeholders (`column1`, `customAttribute1`), names the SDK passes through (interface attribute names, the extra
sections of Trigger Run) and spellings already handled in [upstream-defects.md](upstream-defects.md) are left out.
This is what remains. Reply fields stay reachable through each record's `AdditionalProperties`, so nothing is lost,
but none of them has a typed property yet.

| Endpoint | Field | Since | What it would give |
|---|---|---|---|
| `GET /V1/CMDB/Topology/OneIPTable` | reply `extSwitchPorts` | R12.1 | External switch ports, a list beside the rows. |
| `POST /V1/GES/Assessment-Library/{Generate,Analyze,Uninstall}` | refusal `runningTaskId` | R13 | On 794001 (a task is already running), the id of the running task, which a caller could wait on instead of failing. |
| `GET /V1/CMDB/Path/Gateways`, `…/Calculation/{id}/OverView` | reply `transIp` | all | A gateway's translated IP. |
| `POST /V3/AAM/Application/Path`, `PUT …`, `POST /V3/AAM/Batch/Add` | request `advancedOption.useCommandWithArguments` | R12.1 | A path option. |
| `POST /V3/AAM/Batch/Add` | reply `aaName`, `autoSetGolden`, `goldenPathType`, `historyApplicationCount`, `latestPathApplication` | R12.1 | The batch import's summary. |
| `POST /V3/CM` | request `defineChangeNodesConfigletTemplate` | R12.3 | A change task's configlet template; the table spells it two ways (NB-API-073). |
| `POST /V1/CMDB/Discovery/Tasks/{id}/Seeds` | request `seeds.frontServerOrGroupAlias` | V8 only | The 8.x seed's front server by alias. |

The field comparison is a one-off script for now. The plan below proposes making it part of `tools/sdk-coverage.py`.

<a id="endpoints-no-test-calls"></a>
### Endpoints no test calls

These 11 endpoints have typed methods, but no test's fake server answers them. Device groups, discovery task
deletion and seeds, device deletion, ADT deletion by path, AAM application deletion and the live access log got
tests with step 5 of the plan.

| Area | Endpoints |
|---|---|
| AAM | `GET /V3/AAM/Applications` (the 404 fallback of Get Application, NB-API-081) |
| Change Management | `POST` and `PUT /V1/CMDB/CM/Tasks/ScheduledTask` (the 404 fallback path) |
| Devices | `PUT /V1/CMDB/Devices/Attributes`, `GET /V1/CMDB/Topology/Devices/{ip}/ConnectedSwitchPort` |
| Discovery | `GET` and `PUT /V1/CMDB/Discovery/Tasks` |
| Modules | `POST /V1/CMDB/Modules/Attributes` |
| Network settings | `PUT /V1/CMDB/NetworkSettings`, `PUT /V1/CMDB/NetworkSettings/TelnetInfo/EnableAccount` |
| Shared device settings | `GET /V1/CMDB/SharedDeviceSettings/APIServerSetting` |

<a id="sdk-methods-without-a-cmdlet"></a>
### SDK methods without a cmdlet

| Client | Methods |
|---|---|
| `NetBrainChangeAnalysisClient` | `StartExportAsync`, `GetExportStatusAsync`. The export cmdlet starts the export and waits for it in one call. |
| `NetBrainDevicesClient`, `NetBrainV8DevicesClient` | `ListGroupDevicesAsync` (a group's devices by path). `Get-NBDeviceGroupMember` reads them by group instead. |
| `NetBrainR11NetworkSettingsClient` | `GetTelnetLoginUsageAsync`, `RefreshTelnetLoginCountsAsync` |
| `NetBrainSitesClient` | `CreateContainerAsync`, `CreateLeafAsync`. `New-NBSite` uses the general create call instead. |

The Change Analysis and site calls are steps that a cmdlet already covers, and `Get-NBNetworkSettingDevice` reads
the devices behind Telnet login usage. `Get-NBDiscoveryLiveLog` now reads the live access log. The gap left in the
module is a way to have NetBrain recount Telnet login usage.

## Where multi-version support falls short

Families are the right unit for **shape**: since R10.1, NetBrain has only added endpoints. Families are too coarse for
**availability**. A family's service types everything its newest release documents, but a server on an earlier
release of that family lacks part of it.

| Family | Endpoints added after the family's first release |
|---|---|
| V8 | 44 (7.1a3: 10, 8.0: 8, 8.01: 5, 8.02: 9, 8.03: 12) |
| R11 | 13 (R11.1: 3, R11.1a: 5, R11.1b: 5) |
| R12 | 44 (R12.1: 25, R12.3: 18, R12.3a: 1) |

`SendAsync` checks a call against the catalog by family (`NetBrainEndpoint.IsAvailableIn`), and typed methods aren't
checked at all. So on an R12.0 server, `r12.Adt.CreateTableAsync(...)` reaches NetBrain and fails there with whatever
it answers for an unknown route. It should be refused before sending, with a message that names R12.1. The same gap
applies at field level: `filterBus` is sent to any server that runs the R12 service.

## Plan for multi-version support

The plan keeps ADR 0002 and adds three things to it: a check against the server's exact release, capability
interfaces where a feature does not follow the family chain, and a coverage gate. Each step below is one pull
request. The project is alpha, so the renames are made outright, without deprecation.

1. **Put shared endpoints at their lowest common family.** *(Done.)* Move `GetNeighborsAsync` and the One-IP table to
   `NetBrainTopologyClient` in the `version=1` form NetBrain documents from 8.01. `NetBrainR12TopologyClient` keeps only
   what R12 added: `filterBus` (`excludeSharedLinks`). The One-IP entry gained `UserFlag`, `ServerType`, `SwitchType`,
   `VlanGroup` and `VlanGroupId`. Still open from the field table: `runningTaskId` on the GES refusal, which waits on
   the API design thread's change to `NetBrainApiException`. The rule for the future: an endpoint goes on the client of the oldest family whose documentation
   has it in the same shape.

2. **Check each call against the server's release, not just its family.** *(Done, except the field-level and
   cmdlet-help parts.)*
   - `NetBrainService.Release` answers the documentation release that the server's product version maps to, for
     example `R12.1`. `NetBrainProductVersion` already parses the version, and the mapping is one table next to
     `FamilyOf`.
   - `NetBrainTransport` checks every request, typed or not, against the catalog's `versions` list before sending.
     `NetBrainRequest.Template` keeps the unexpanded path, so the lookup works for typed calls too.
   - A call the release doesn't document is refused locally with `NetBrainApiException`, kind `NotSupported`, and a
     message that names the release that added it.
   - `NetBrainClientOptions.CheckRelease` (on by default) turns the check off, for servers that run hotfixes ahead
     of the documentation.
   - The catalog extractor writes each endpoint's request fields per release. Optional parameters added mid-family,
     such as `filterBus`, are then refused the same way when they are set.
   - Cmdlets inherit the check. Their help gets a "Requires NetBrain R12.1 or later" line, generated from the same
     data by `tools/update-help.ps1`.

3. **Add interfaces for capabilities, alongside the classes.**
   - Each area client gets an interface for its family's surface. `INetBrainTopologyClient` is the core one, and
     `INetBrainR12TopologyClient : INetBrainTopologyClient` adds what R12 added. The services get the same pairs, from
     `INetBrainService` to `INetBrainR13Service`.
   - The classes stay as they are. The interfaces give DI registration and test doubles that don't depend on
     `virtual` and protected constructors.
   - A feature that more than one family has, but not along the chain, becomes a capability interface implemented
     by each family's client. Asking for it is `netbrain.Topology is INetBrainNeighbors neighbors`, or
     `client.GetServiceAsync<INetBrainR12Service>()`, which `GetServiceAsync<TService>` already supports for classes.
   - Nothing in today's catalog needs a capability interface after step 1. The interfaces are there so that the next
     breaking release can split a family without breaking callers.
   - `PublicAPI.Unshipped.txt` records the interfaces. ApiCompat then keeps each one additive within a family.

4. **Make coverage a gate.** *(Done for typed endpoints; the field report is still to come.)*
   - `tools/sdk-coverage.py --check` joins the catalog check in CI, once the CI work in progress lands.
   - The field comparison moves into the script as a second report, with an allow-list of deliberate pass-throughs.
   - The rule: moving a pin (CONTRIBUTING, "Moving to a new NetBrain release") shows the new release's untyped
     endpoints and unmodelled fields in the same diff as the catalog. Each one is then typed, or allow-listed with a
     reason.

5. **Close the module and test gaps.** *(Mostly done: `Get-NBDiscoveryLiveLog`, and tests for 11 more endpoints.)*
   - Add `Get-NBDiscoveryLiveAccessLog`, and a cmdlet for Telnet login usage and its refresh, such as
     `Get-NBNetworkSettingUsage -Refresh`.
   - Add fake-server tests for the 22 endpoints listed above. The device-group and discovery task calls come first,
     since they make changes.

Steps 1 and 2 matter most to users: step 1 brings neighbor and One-IP reads to V8 and R11 servers, and step 2 turns a
confusing error from NetBrain into a clear local refusal. Steps 3 to 5 can follow in any order.
