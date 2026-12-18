<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Changelog

All notable changes are recorded here, in the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format; versions
follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- **Live events and telemetry.** NetBrain has no push API, so the SDK polls and yields only what is new or changed:
  `Events.WatchAsync` (Event Console), `AuditLogs.WatchAsync`, `Discovery.WatchAsync` and `RunAndWatchAsync` (status,
  live log lines and per-device outcomes with failed checks), `Benchmark.WatchAsync` and `Plugins.WatchRunLogAsync`,
  each taking `NetBrainWatchOptions` (interval, `Since`). `services.AddNetBrainTelemetry(...)` runs chosen watches as a
  hosted service that writes each item as a structured log (events 2100 to 2110) and counts them on the
  `Community.NetBrain` meter (`netbrain.events`, `netbrain.audit_log.entries`, `netbrain.discovery.devices`,
  `netbrain.benchmark.runs`, `netbrain.plugin.log_entries`) beside a `netbrain.client.request.duration` histogram, ready
  for OpenTelemetry. New dependency: Microsoft.Extensions.Hosting.Abstractions.
- **`Watch-NBEvent`, `Watch-NBAuditLog`, `Watch-NBDiscovery` (`-Start`, `-Failures`), `Watch-NBBenchmark` and
  `Watch-NBPluginLog`** stream the same updates to the pipeline until Ctrl+C.
- **`Get-NBNetworkSettingUsage`** reads Telnet login usage, and `-Refresh` has NetBrain recount it first.
- **The last unmodelled fields**: `NetBrainApiException.RunningTaskId` and `AdditionalProperties`, the gateway's
  `ResolvedFor` (`transIp`), the AAM batch import's summary and options, the One-IP table's `ExtSwitchPorts`, the 8.x
  seed's `FrontServerOrGroupAlias`, and `NetBrainEvent.Level`.

- **Documentation front door.** Install and a five-minute quickstart for PowerShell and one for .NET under Get started,
  and a landing page and a professional theme for the documentation site. The README, the wiki and the site each have
  one job: the README is what, install and a one-minute start; the wiki has learning paths, two tutorials, recipes for
  PowerShell and .NET, an FAQ and troubleshooting, written in `wiki/` and published on every push to main; the site is
  the complete guide and reference.
- **Ready for the public.** A Code of Conduct, issue and pull request templates, private vulnerability reporting in
  SECURITY.md, and the full licence, trademark and warranty disclaimer in docs/LEGAL.md and the README.

- **A client from configuration.** `services.AddNetBrainClient(configuration.GetSection("NetBrain"))` (and its keyed
  form) and `NetBrainClientBuilder.WithConfiguration` read the endpoint, release, tenant and domain, timeouts and one
  credential from `appsettings.json`, user secrets or the environment, and name the key when a value does not parse.

- **`Get-NBDiscoveryLiveLog`** reads the live access log of a discovery task's devices, for the addresses piped to it.
- **Calls checked against the server's exact release**: every call, typed or not, is refused before it is sent when
  the release the server reports is older than the first that documents the endpoint, such as an ADT call on R12.0
  (`NetBrainApiException`, kind `NotSupported`, naming that release; log event 1013). `NetBrainService.Release` and
  `NetBrainProductVersion.Release` name the server's documentation release; `WithReleaseCheck(false)` turns the check
  off. A pinned family is still checked by family only.
- **Neighbors and the One-IP table on every family**: `GetNeighborsAsync` and `EnumerateOneIpTableAsync` move from
  `NetBrainR12TopologyClient` to `NetBrainTopologyClient`, in the `version=1` form NetBrain documents from 8.01; the
  One-IP table is asked for once on 8.x, which has no paging, and paged by index from R10.1. `Get-NBNeighbor` and
  `Get-NBOneIpEntry` no longer need R12. R12 adds `GetNeighborsAsync(..., excludeSharedLinks, ...)` and
  `Get-NBNeighbor -ExcludeSharedLink` (`filterBus`). `NetBrainOneIpEntry` gains `UserFlag`, `ServerType`,
  `SwitchType`, `VlanGroup` and `VlanGroupId`.
- **SDK coverage report**: docs/sdk-coverage.md and .csv say, per service family, which documented endpoints have a
  typed method and a test, list the remaining gaps, and set out the plan for checking calls by release.
  `tools/sdk-coverage.py` regenerates the CSV; CI runs its `--check`, which also fails on any endpoint a family
  documents without a typed method unless `ALLOW_UNTYPED` lists it with a reason.
- **25 more reviewed defects** in docs/upstream-defects.md (NB-API-034 to NB-API-058: sites, paths, triggers, device
  attributes, users, roles and external authentication), 58 in all.

- **Sites** (Site Management): `NetBrainService.Sites` reads the site tree and site devices and makes changes inside a `NetBrainSiteTransaction` that heartbeats while open and is always ended (committed, or discarded on dispose); R11 and later add site properties and dynamic search (`NetBrainR11SitesClient`); cmdlets `Get-NBSite`, `Get-NBSiteDevice`, `New-NBSite`, `Remove-NBSite`, `Add-NBSiteDevice`, `Remove-NBSiteDevice`, `Set-NBSiteDevice`, `Get-NBSiteProperty`, `Set-NBSiteProperty` and `Set-NBSiteDynamicSearch`, each making its changes in one transaction of its own.
- **Device data**: device, interface and module attributes and their schema definitions, current-baseline device data
  (and its data tables on R12+), a device's front server, layer 2 and layer 3 topology builds with
  `RunBuildAndWaitAsync`, and benchmark tasks with `RunAndWaitAsync` that answers the run it started (run results on
  R10.1+, built-in live data and Analysis Plugins on R13); 18 cmdlets from `Get-NBInterface` to `Start-NBBenchmarkTask`.
- **Paths, maps and triggered diagnoses**: `NetBrainService.Paths` resolves a source's gateway and calculates the path in the
  body of the server's release (the 8.x flat body on `NetBrainV8Service`), with state, `RunAndWaitAsync` and Path Browser
  on R10.1 and later; `Maps` exports and deletes maps; `Triggers` runs an API stub with one typed map per documented
  mode; and the cmdlets `Resolve-NBGateway`, `Start-`, `Get-` and `Stop-NBPathCalculation`, `Get-NBSavedPath`,
  `Export-NBMap`, `Remove-NBMap` and `Invoke-NBTrigger`.
- **Users, roles, device access policies and external authentication**: `NetBrainService.Users` (accounts and usage reports; AD and LDAP sync from R11), `.Roles` and `.DeviceAccessPolicies` (policies and who holds them), and `NetBrainR12Service.ExternalAuthentication` on NetBrain's misspelled `ExternalAuthtication` path (sent once more under the corrected spelling on HTTP 404); 23 cmdlets from `Get-NBUser` to `Find-NBExternalGroup`, secrets taken only as `SecureString` or `PSCredential` and never printed.
- **Tenant and domain management**: `NetBrainService.Tenants` creates and changes tenants and domains with a licence
  per module and network technology on `/V3` (with a tenant's own MongoDB databases, whose passwords are never
  printed), deletes them, and gives users access to tenants and to domains with their roles there or takes it away;
  `NetBrainV8Service.Tenants` creates and changes them by node count on `/V1`, and sends a creation once more on `/V2`
  when a server answers HTTP 404, as R10 and R10.0a document it. Cmdlets `New-NBTenant`, `Set-NBTenant`,
  `Remove-NBTenant`, `Add-NBTenantUser`, `New-NBDomain`, `Set-NBDomainProperty`, `Remove-NBDomain`, `Add-NBDomainUser`
  and `Remove-NBDomainUser`, which name tenants and domains by name or id and send what a change leaves out as
  NetBrain has it. Four more reviewed defects (NB-API-059 to NB-API-062) record where these pages disagree with
  themselves.

- **Licences and automation resource sharing** (R10.1 and later): `NetBrainR11Service.Tenants` answers the licence
  templates new tenants and domains are filled in from, the system's licence with each module's remaining amount and
  status, and shares runbook templates, Qapps, data view templates and parsers with other tenants;
  `NetBrainR12Service.Tenants` adds what each domain uses of its licence (nodes per device type, seats). Cmdlets
  `Get-NBLicenseTemplate`, `Get-NBSystemLicense`, `Get-NBDomainLicenseUsage` and `Copy-NBAutomationResource`. Four more
  reviewed defects (NB-API-063 to NB-API-066), 66 in all.

- **Shared device settings** (8.03 and later, every family): `NetBrainService.SharedDeviceSettings` reads devices'
  front server, locks, CLI, SNMP and API server settings (all, or one section), 100 devices to a call and paged, and
  changes each section, sending only what is given; CLI passwords and SNMP community strings are left out of every
  record's `ToString`. Cmdlets `Get-NBDeviceSetting`, `Set-NBDeviceBasicSetting`, `Set-NBDeviceCliSetting`,
  `Set-NBDeviceSnmpSetting` and `Set-NBDeviceApiServer`, which take credentials as `PSCredential` and community
  strings as `SecureString`. Reviewed defects NB-API-067 (the 8.x update tables nest a body no example nests) and
  NB-API-068 (the pages' differing field names), 68 in all.

- **Network settings**: `NetBrainService.NetworkSettings` adds, changes and deletes the Telnet/SSH and privilege
  logins, SNMP v1/v2c and v3 credentials, jump boxes and SSH private keys discovery and live access use, several kinds
  in one call, every secret left out of `ToString`; from R11.1 it lists the Telnet/SSH logins with their device counts
  and pages the devices that use one, from R11.1a it recounts and checks them, and from R12 it lists every setting
  of every kind (R12.3) and changes a CLI account's password wherever it is used. Cmdlets `Get-NBNetworkSetting`,
  `New-NBNetworkSetting`, `Set-NBNetworkSetting`, `Remove-NBNetworkSetting`, `Get-NBNetworkSettingDevice` and
  `Set-NBCliLoginCredential`, which refuse a parameter given for another kind and take every secret as a
  `PSCredential` or `SecureString` (or a key from `-KeyPath`). Reviewed defect NB-API-069.

- **Tune device access** (every family): `NetBrainService.DeviceTuning` starts a tune task (ping, SNMP, CLI login
  and enable mode, for named devices or all), reads its results 100 devices at a time, and `RunAndWaitAsync` follows
  it to the end; the SNMP community string a result carries is left out of `ToString`. Cmdlets `Start-NBDeviceTune`
  (piped devices in one task, `-Check`, `-Wait`) and `Get-NBDeviceTuneResult`. Reviewed defect NB-API-070, 70 in all.

- **Change Management**: `NetBrainService.ChangeManagement` binds a runbook to an ITSM ticket (answering the runbook's
  URL), passes on the ticket's approval state, and from 8.02 schedules an approved runbook and reads, moves and deletes
  its scheduled task, by runbook or by ticket, in UTC; `NetBrainR12Service.ChangeManagement` (R12.3 and later) creates a
  change task from configlets or script templates with its template variables, executes it with an optional time to
  live, reads the execution of each Define Change node, and `ExecuteAndWaitAsync` follows it to the end. Cmdlets
  `Connect-NBChangeTicket`, `Set-NBChangeApproval`, `New-`, `Get-`, `Set-` and `Remove-NBChangeSchedule`, `New-`,
  `Start-`, `Get-` and `Remove-NBChangeTask` and `Get-NBChangeTaskExecution`. Reviewed defects NB-API-071 (the
  scheduled task path spelled three ways on each page), NB-API-072 and NB-API-073, 73 in all.

- **Event Console and Event Driven Trigger** (every family): `NetBrainService.EventConsole` reads events by scope,
  level and time, and acknowledges, closes and deletes them, answering a partial success (status code 790210) with
  NetBrain's words rather than throwing; `NetBrainService.TriggeredEvents` (8.02 and later) sends a third-party ticket
  as an event and reads how NetBrain handled it. `NetBrainTransport.SendRawAsync` takes status codes to read as answers.
  Cmdlets `Get-NBEvent`, `Set-NBEvent` (`-Acknowledge`, `-Close`; piped events in one call, a partial success as a
  warning), `Remove-NBEvent`, `New-NBTriggeredEvent` (a hashtable, object or JSON ticket) and `Get-NBTriggeredEvent`.
  Reviewed defects NB-API-074 and NB-API-075, 75 in all.

- **Triggered Automation Framework and the API Triggered Task Report** (R10.1 and later):
  `NetBrainR11Service.TriggeredAutomation` triggers diagnoses from third-party events by incident type, by hand with a
  Triggered Diagnosis definition's parameters, or by running an incident type's diagnosis directly; reads a task's first
  results, and from R11.1b its full results (repeat runs, follow-ups, Change Management runbooks, NetBrain's AI summary)
  a page of new tasks at a time; `WaitAsync` follows a task to the end; posts messages to incidents, creates IT System data
  models, checks the user's privileges, answers Incident Portal tokens (left out of `ToString`) and, from R11.1, the
  incidents API triggers made. Cmdlets `Start-NBTriggeredDiagnosis` (`-Wait`), `Get-NBTriggeredDiagnosisResult`,
  `Get-NBTriggeredDiagnosisDefinition`, `Update-NBIncident`, `Set-NBItSystemDataModel`, `Test-NBPermission`,
  `Get-NBIncidentPortalTicket` and `Get-NBIncidentReport`. Reviewed defects NB-API-076 (`options` against `option`,
  status code 0) and NB-API-077 (the report's reply), 77 in all.

- **TAF Lite** (R12 and later): `NetBrainR12Service.TafLite` runs the Network Intent columns of an ADT view added to TAF
  Lite by its endpoint and pass key (left out of `ToString`), with row and column filters, data source and raw data;
  `RunAndWaitAsync` follows the task to its intents' result ids; reads those results and a Network Intent's latest
  results (status codes, CSV tables, raw data, maps) and a page of the view's rows, by column name with `GetRow`; and
  downloads zipped results through `NetBrainTransport.DownloadAsync`, which streams a file and reads a JSON reply as a
  refusal. Cmdlets `Start-NBTafLiteTask` (`-PassKey` as a `SecureString`, `-Wait`), `Get-NBTafLiteTask`,
  `Get-NBIntentResult`, `Get-NBAdtData` (one object per row) and `Save-NBDownload` (no partial file on a refusal).
  Reviewed defect NB-API-078, 78 in all.

- **Files and reports**: `NetBrainService.Files` lists NetBrain's file tree by folder id or (R11.1b+) folder path, resolves
  a folder's path to its id, and downloads files and folders; `.ChangeAnalysis` (8.03+) exports Change Analysis reports by
  time span, data type code and device, and `ExportAsync` waits until every file is processed and downloads the report;
  `.AuditLogs` (8.03+) reads the audit log 100 entries to a call as it is enumerated; `NetBrainR12Service.Search` finds
  device names by keyword. `NetBrainTransport.DownloadAsync` now answers the file name a reply's `Content-Disposition`
  gives, stripped of any folder. Cmdlets `Get-NBFile`, `Resolve-NBFolder`, `Save-NBFile`,
  `Export-NBChangeAnalysisReport`, `Get-NBAuditLog` and `Find-NBDevice`; `Save-NBFile`, `Save-NBDownload` and the report
  export take a folder as `-Path` and name the file as NetBrain does. Reviewed defect NB-API-079, 79 in all.

- **Manual ADTs** (R12.1 and later): `NetBrainR12Service.Adt` creates, reads (by id or path), locks, unlocks and deletes
  manual Automation Data Tables, adds and deletes their static columns, and adds rows and updates or deletes the rows
  that match a condition, rows being dictionaries of column names and typed values; a lock's password is left out of
  `ToString`. Cmdlets `Get-NBAdtTable`, `Get-NBAdtRow` (one object per row), `New-NBAdtTable`, `Remove-NBAdtTable`,
  `Add-NBAdtColumn`, `Remove-NBAdtColumn`, `Add-NBAdtRow` (piped hashtables in one call), `Set-NBAdtRow`,
  `Remove-NBAdtRow`, `Lock-NBAdtTable` (`-Password` as a `SecureString`) and `Unlock-NBAdtTable`. Reviewed defect
  NB-API-080, 80 in all.

- **AAM** (Application Assurance Module, R12.1 and later): `NetBrainR12Service.Aam` creates, reads (by id or name),
  updates and deletes applications with the devices they run on and their weights; adds, reads (by id or by
  application and path name), updates and deletes application paths with their advanced options; adds and deletes paths
  in batches by application name; and answers the report of each path's last verification. Cmdlets
  `Get-`/`New-`/`Set-`/`Remove-NBAamApplication`, `Get-`/`Add-`/`Set-`/`Remove-NBAamPath` (one by id, or an
  application's paths by name), `Import-NBAamPath` (rows from `Import-Csv` in one batch) and `Get-NBAamReport`.
  Reviewed defect NB-API-081, 81 in all.

- **API Server Management**: `NetBrainService.ApiServers` lists the domain's API servers (R10.0a+) and changes an API
  server's user name and password (8.02+); adds (key-based or role-based), lists, reads, re-keys and deletes AWS
  accounts (R10.0a+); lists Azure accounts and changes their included and excluded virtual networks (R10.1+); and
  deletes a cloud or controller instance's discovered data (R10+). Secrets travel in request bodies only and are left
  out of every record's `ToString`. Cmdlets `Get-NBApiServer`, `Set-NBApiServerCredential` (`PSCredential`),
  `Get-`/`New-`/`Set-`/`Remove-NBAwsAccount` (`-SecretAccessKey` as a `SecureString`), `Get-`/`Set-NBAzureAccount` and
  `Remove-NBTechInstance`. Reviewed defect NB-API-082, 82 in all.

- **Network Definitions and Data Center Operation** (R12 and later): `NetBrainR12Service.NetworkDefinitions` reads
  (paged until `hasMore` ends), creates, updates and deletes Network Definitions (R12.3+); `.DataCenter` reads a data
  center's state (R12.3+) and activates or deactivates it, lists Front Servers and Front Server Controllers with their
  tenants (R12.3+), and moves named tenants, or every tenant of a controller, to another controller. Changes NetBrain
  answers with `success: false` come back as `false`. Cmdlets `Get-`/`New-`/`Set-`/`Remove-NBNetworkDefinition`,
  `Get-`/`Set-NBDataCenterStatus`, `Get-NBFrontServer`, `Get-NBFrontServerController` and `Move-NBTenant`, which write
  `success: false` as an error. Reviewed defect NB-API-083, 83 in all.

- **R13's NetBrain Download, GES Assessment Library and Plugin**: `NetBrainR13Service.DownloadLibraries` lists NetBrain
  Download libraries and their tasks, installs and uninstalls them or some of their tasks, and `WaitAsync` follows an
  install to its tasks' states (R13.0.1+); `.AssessmentLibrary` lists the Golden Assessment Library's assets and starts
  analyze, generate and uninstall tasks (an uninstall needs a selector, so nothing is removed by accident), and
  `WaitAsync` reads 791006 as "not visible yet" for a task's first seconds (R13.0.1+); `.Plugins` reads, creates and
  updates private plugins with their source files, runs one once and follows it (`RunAndWaitAsync`) to its state and log,
  and reads, creates and updates scheduled plugin tasks with a typed frequency (`NetBrainPluginFrequency.Once`,
  `Hourly`, `Daily`, `Weekly`, `Monthly`) and a schedule whose UTC midnights `NetBrainPluginSchedule.Starting` works out
  from a time zone. Cmdlets `Get-NBDownloadLibrary`, `Get-NBDownloadLibraryTask`, `Get-NBDownloadLibraryStatus`,
  `Install-`/`Uninstall-NBDownloadLibrary`, `Get-NBAssessmentAsset`, `Get-NBAssessmentTask`,
  `Start-NBAssessmentAnalysis`, `Start-NBAssessmentGeneration`, `Uninstall-NBAssessmentAsset`, `Get-`/`Set-NBPlugin`
  (source files read from this machine), `Start-NBPlugin`, `Get-NBPluginRun`, `Get-NBPluginLog` and
  `Get-`/`Set-NBPluginSchedule`, the long-running ones with `-Wait`. Reviewed defect NB-API-084, 84 in all.
- **The 8.x family's licence nodes** (License Node Information, 8.02 to R10.0a): `NetBrainV8TenantsClient.GetSystemLicenseAsync`
  reads the system's licence nodes and each tenant's and domain's share on `/V1`, which every example of the page calls,
  and asks once more on `/V2`, R10's heading, when a server answers HTTP 404; R10's table shape (module and network
  technology lists) is read too. `Get-NBSystemLicense` now answers on these releases as well, showing each tenant's and
  domain's nodes. Reviewed defect NB-API-066 now records that R10's example answers the 8.03 tree and that a tenant's
  "used" nodes are those assigned to its domains.

- **Help for every cmdlet**: `Get-Help` now shows a synopsis, description, parameter text, inputs and outputs, notes
  where they apply, and 271 examples for each of the 208 cmdlets, and `Get-Help about_Community.NetBrain` explains connecting, release
  families, Invoke-NBApi, pipelines and waiting. The help is platyPS Markdown in `docs/reference`, kept in step with
  the doc comments by `tools/update-help.ps1`; `Get-Help -Online` opens a command's page. `HelpTests` checks that every
  example binds to the module's real commands and parameters ([ADR 0007](docs/adr/0007-cmdlet-help.md)).

- **A documentation site** built by docfx (`docfx.json`): a five-lesson learning path for PowerShell administrators
  and one for C# developers, each lesson with exercises and answers; how-to guides for each; a "How it works" page;
  the cmdlet reference, the API reference from the doc comments, a log events page listing all 40 events by id, and
  the endpoint and defect reports. Every C# sample is compiled from `samples/NetBrain.Samples`, and every PowerShell
  sample on the site and in the README is checked against the module by `HelpTests`
  ([ADR 0008](docs/adr/0008-documentation-site.md)).

- **Continuous integration** (`.github/workflows`): every pull request and push to main builds and tests on Linux and
  Windows and runs the gates in CONTRIBUTING.md, the cmdlet help, catalog, log event and shellcheck checks included;
  the docfx site is built strictly, and published to GitHub Pages and scanned by CodeQL once the repository variables
  `DEPLOY_PAGES` and `CODE_SCANNING` turn them on. Dependabot proposes NuGet and action updates weekly.

### Changed

- **`Find-NBDevice` pages the PowerShell way.** `-First` and `-Skip` (`SupportsPaging`) replace `-Limit` and `-Index`,
  and without `-First` every match is written, 100 a call. `Get-NBDevice -Hostname` now takes strings from the
  pipeline, so `Find-NBDevice core | Get-NBDevice` reads the devices found.

- **One exception for every refusal.** `NetBrainVersionException` and `NetBrainNotFoundException` are gone: a call the
  server's release lacks is `NetBrainApiException` with `Kind` `NotSupported`, and a name that matches nothing has
  `Kind` `NotFound`, so one `catch` with a `when` on `Kind` handles every failure NetBrain or the SDK reports. The new
  `NetBrainApiException(kind, message)` constructor makes one for tests and mocks. In the module the error id for a
  release that lacks a command is now `NetBrainRefused.NotSupported` (was `NetBrainVersion`), and a missing name is
  `NetBrainRefused.NotFound` (was `NetBrainNotFound`).

- **The learning path's samples run in the tests**: `samples/NetBrain.Samples` is compiled into the SDK tests too, and
  `SampleTests` runs lessons 2 to 4, the site transaction guide, the untyped call and the test-double sample against
  the fake server, so an example the documentation shows cannot stop working unnoticed.

- **Tab completes what NetBrain names**: tenants, domains (of the `-Tenant` typed), device groups, discovery tasks and
  roles complete on the 39 parameters that take them, from the connected server, kept for a minute per connection.
  A connection made with `-SessionPerCommand` is never asked, and a server that does not answer within five seconds
  offers nothing rather than an error.

- **`Import-Csv | New-NB…`**: `New-NBUser`, `New-NBRole`, `New-NBTenant` and `New-NBDeviceGroup` take their plain
  parameters from the pipeline by property name, so a CSV with a row per user, role, tenant or group creates them all.
  Passwords and other secrets are never taken from the pipeline.

- **`Get-NBDevice` takes hostname patterns**: `Get-NBDevice core*, edge?` matches without regard to case on the
  devices NetBrain lists for the other parameters, since NetBrain matches hostnames exactly.

- **Request records instead of long optional lists.** `Users.GetUsageReportAsync` and `GetUsageDetailsAsync` take a
  `NetBrainUsageQuery` (tenant, domain, period); `R11Benchmark.GetResultDevicesAsync` is `ListResultDevicesAsync`
  with a `NetBrainBenchmarkResultQuery`; `Devices.DeleteAsync` takes hostnames first, both lists optional.

- **One naming rule for collections** (ADR 0004): members that answer a collection's members are `List…Async`, and
  the area's name is no longer repeated. Renamed: `ApiServers.GetApiServersAsync` to `ListAsync`,
  `GetAwsAccountsAsync` and `GetAzureAccountsAsync` to `List…`; `AssessmentLibrary.GetAssetsAsync`,
  `Benchmark.GetRunsAsync`, `DataCenter.GetFrontServersAsync` and `GetFrontServerControllersAsync`,
  `DeviceAccessPolicies.GetPolicyUsersAsync` and `GetUserPoliciesAsync`, `DeviceGroups.GetMembersAsync`,
  `Devices.GetGroupDevicesAsync`, `Discovery.GetSeedsAsync`, `DownloadLibraries.GetTasksAsync`,
  `Sites.GetChildSitesAsync` and `GetDevicesAsync`, and `TriggeredAutomation.GetDiagnosesAsync` to `List…`;
  `DownloadLibraries.GetLibrariesAsync` and `EventConsole.GetEventsAsync` to `ListAsync`. Cmdlets are unchanged.

- **One shape for long-running work.** Every `RunAndWaitAsync`, `ExecuteAndWaitAsync` and `WaitAsync` takes a
  `NetBrainPollingOptions` (`Interval`, `Timeout`; `Timeout.InfiniteTimeSpan` waits until the work ends) in place of
  separate `pollInterval` and `timeout` parameters, and all of them poll through one loop. Areas whose work has an id
  can now take up a wait from any process: `DeviceTuning.WaitAsync`, `TafLite.WaitAsync`, `Plugins.WaitAsync` and
  `ChangeManagement.WaitAsync` join the existing ones. `Plugins.RunAndWaitAsync` answers a `NetBrainPluginRun` record
  instead of a tuple, and `AssessmentLibrary.WaitAsync` no longer takes `notVisibleFor` (it is 30 seconds, as
  NetBrain's example waits). `Topology.RunBuildAndWaitAsync` takes one too, and the new
  `Topology.WaitForBuildAsync` takes up a build that another process started.

- **The public API files are listed once**: the analyzer package adds `PublicAPI.Shipped.txt` and
  `PublicAPI.Unshipped.txt` itself, and `Directory.Build.targets` listed them a second time.
- **Default PowerShell views for every record a command writes**: 81 views, up from 6, each choosing its columns for
  the admin reading them: the record's name first, then its description and the state, time and count fields that
  tell rows apart. GUIDs, secrets and raw payloads stay on the object (`Format-List *` shows them); the tenant and domain
  views no longer lead with GUIDs, the device view adds the description, and the system licence shows each item's free
  amount of its most ([ADR 0006](docs/adr/0006-powershell-views.md)). `ViewTests` keeps every output type covered and
  its columns valid.
- **The endpoint catalog reads pages that have no method line** from their own examples: Build L3 Topology is now
  listed for every family and the three Event Console calls are listed at all; and 8.x Get Device Group is read as the
  list call its examples make, not the name its heading adds: 258 endpoints (245 on R13), 129 in every family.

### Fixed

- **LINQ conditions joined by `&&` on one field narrow, as `&&` does.** `core.Contains(d.Hostname) && east.Contains(d.Hostname)`
  asked NetBrain for either list; `d.Vendor == "Cisco" && d.Vendor == "Juniper"` asked for Juniper alone. The lists are
  now intersected, and a condition that contradicts itself matches no device without asking NetBrain.
- **Paging that a server's quirk could make endless.** Audit logs, a tune task's results, the One-IP table on R10.1 to
  R12.0 and a Telnet/SSH login's devices read one long page as the last when the server ignores the page size, and a
  tune task's results stop when a server that ignores `begin` answers the first page again.
- **`NetBrainClientBuilder.Configure`** set the options past the `With` methods' checks: a zero timeout, more than 10
  retries, a relative endpoint or an undefined family now fail `Build` with the reason.
- **`SendAsync` and `Invoke-NBApi` take a path copied from NetBrain's pages** with `/ServicesAPI/API` in front, rather
  than calling `/ServicesAPI/API/ServicesAPI/API/...`.
- **`Invoke-NBApi -Query`** sends Booleans as `true`/`false` (not .NET's `True`), dates in ISO 8601, and leaves out a
  `$null` value; a `-Body` that is not JSON is an error record (`NetBrainArgument`) rather than a crash.
- **`Connect-NBServer`**: `-Scheme` no longer keeps the other scheme's default port (`https://host -Scheme Http` was
  `http://host:443`), `-Port` takes 1 to 65535, and an address that does not parse or a login that would travel over
  http without `-AllowUnencryptedCredential` is a terminating error record rather than an unhandled exception.
- **`Get-NBNeighbor`** takes hostnames piped as text, as the other device commands do.
- **Commands stop their work when a later command ends the pipeline.** `Get-NBDevice | Select-Object -First 3` went
  on reading pages in the background, and with `-SessionPerCommand` signed in again after signing out; the work is now
  cancelled and awaited however the pipeline ends.
- **An empty pipeline is no longer "every device"**: `Get-NBDevice -Filter ... | Start-NBDeviceTune` with no match
  tuned the whole network unasked, and `Get-NBDeviceSetting` read every device's settings.
- **Removing seeds**: `RemoveSeedsAsync` sent an empty list as no list, which NetBrain answers by removing every seed;
  it now needs at least one address, and `RemoveAllSeedsAsync` removes them all on purpose (NB-API-024).
  `Remove-NBDiscoverySeed` without addresses honours `-WhatIf` and `-Confirm:$false`, and `-Force` skips its question.
- **Timeouts are `TimeoutException`**, as documented, not Polly's `TimeoutRejectedException`, which the module turned
  into terminating errors; retry delays and per-attempt timeouts run on the injected `TimeProvider`.
- **No session is left behind**: a sign-in whose working tenant or domain cannot be applied ends the session it
  opened (each call opened another); `DisposeAsync` releases the client even when signing out times out or answers
  garbage; a timed-out heartbeat no longer ends a site transaction's keep-alive; `Disconnect-NBServer` waits at most
  five seconds per connection; `Remove-Module` signs out its own runspace's connections and forgets them, instead of
  disposing every runspace's and leaving them listed. `SetWorkingDomainAsync` signs in again once, as every call does.
- **Paging**: `Devices.GetAsync` asked for one device, below the 10 to 100 every release accepts (page sizes, and
  `Get-NBDevice -PageSize`, are now 10 to 100); Telnet login usage skipped one device a page (that call takes the last
  index unchanged); R12.0's One-IP table, which has no cursor, is read by index past its first page.
- **TAF Lite results include the raw data by default**: "every part" sent 0, which NetBrain defines as everything but
  the raw data; every part number is sent now (NB-API-078 records the pages' two numberings).
- **8.x**: a `DeviceType` filter, which 8.x cannot apply, is refused rather than sent; group devices accept a group's
  full path and send its name, as the 8.x path takes.
- **Untyped calls**: `SendAsync` and `Invoke-NBApi` reach endpoints only one release of a family documents (R10's
  `/V2` tenant and licence calls, R12.1's `/V3/AAM/Applications`, R11.1a's `EnableAccount`), which no family allowed;
  a status code sent as text is read on untyped calls and downloads; a path value of `.` or `..`, which would call
  another endpoint, is refused.
- **Refusals**: 795026 (API access control) is `Permission`, 795011 (licence out of range) `Validation`, and an
  unknown code beside an HTTP error status takes that status's kind.
- **`Connect-NBServer`** takes `-Tenant` and `-Domain` by name or id, as documented, and refuses `-Domain` without
  `-Tenant`, which it ignored; `Get-NBNetworkSetting` on R12 and R12.1 lists the Telnet/SSH logins, as R12.3's list of
  every setting is not there.
- **JSON bodies** carry dates as ISO 8601 and unsigned numbers as numbers, not in this machine's culture or as text.
- **Scheduled plugin tasks** need their own id (`SetScheduleTaskAsync`), so a task NetBrain saves despite refusing the
  call can be found (NB-API-084). The `-WhatIf` text of change schedules shows UTC times.
- **Documentation**: release notes corrected (Event Console from 8.0, `AccessCode` from R11.1b, `Get-NBBenchmarkResult`
  from R10.1, external authentication from R12.3), the R12 and R13 service summaries and the README's service table
  brought up to date, ten commands given descriptions, NB-API-017 and NB-API-031 marked superseded by 071 and 074.
- **Tooling**: `tools/regenerate-catalog.sh --check` overwrote the generated files before comparing; it now checks in a
  temporary folder. `tools/refresh-public-api.sh` fails when the build still fails and marks shipped removals.
  `HelpTests` skipped six PowerShell samples after other code blocks and compared help examples by title only; the
  README's C# is now the compiled `samples/NetBrain.Samples/Readme.cs`. The about topic keeps wrapped inline code and
  lists intact. A committed `PublicAPI.Shipped.txt.tmp` is gone, and each public type is in a file of its own.

- **Whole numbers in replies come out as whole numbers in PowerShell.** The module's JSON reader picked `Int64` or
  `Double` with a conditional expression whose type is `Double`, so `Invoke-NBApi` and every cmdlet that writes NetBrain's
  JSON as objects turned `3` into `3.0`; they now write `Int64` for whole numbers.

- **Servers of 7.1 to 8.01 connect without pinning the family**: the client picks the service from Get Product Version,
  which NetBrain documents from 8.02 on, so these servers failed with a bare refusal. A server that signs in but answers
  that call with HTTP 404 is now taken for the 8.x family, logged as event 1012.
- **`Invoke-NBApi /V1/CMDB/DeviceGroups` is no longer refused on 8.x**: the catalog took 8.x Get Device Group's
  heading, which adds a group name no example sends, and so listed the call for R10.1 on only.
- **Deleting a user without naming its server works on 8.01 and later**: `DeleteAsync` and `Remove-NBUser` sent
  the user name alone, a path only 7.1a1 and 8.0 document. The account is now looked up first and a local one deleted
  as `/{user}/NetBrain`; an unknown name is `NetBrainApiException` (`Kind` `NotFound`), a name several servers share is NetBrain's own
  refusal, and a server that answers the two-segment path with HTTP 404 is sent the name alone once more.
- **Neighbors of every device are answered on R12 and later**, not only the first page's: NetBrain answers Get Device
  Neighbors 50 devices at a time unless asked for up to 100, and `GetNeighborsAsync` (and `Get-NBNeighbor`, which
  sends every piped device in one call) read a single page. Devices are now asked for 100 at a time, each call paged
  on with `skip` until every device is answered or a page adds none.
- **On .NET 10, a field a reply leaves out reads as the record's default** (an empty string or list), no longer as
  null where the type says it cannot be: .NET 10's JSON source generator sets an omitted init-only property to null,
  overwriting its initializer. Fifty-eight properties in 36 records, from `NetBrainRole.Privileges` to
  `NetBrainExternalAuthentication.Server`; .NET 11 was not affected.

## [0.1.0-alpha.1] - 2026-12-11

### Added

- **One service per NetBrain release family over a shared core** (ADR 0002): `NetBrainService`, then
  `NetBrainV8Service`, `NetBrainR11Service`, `NetBrainR12Service` and `NetBrainR13Service`, each adding or overriding
  only what its release changed; the client picks one from the server's reported release or a pinned family.
- **Typed clients** for devices (LINQ filtering translated to NetBrain's own `filter`, streamed paging), device groups,
  discovery (including `RunAndWaitAsync`), tenants and domains, and topology (neighbors and One-IP table on R12+).
- **Every documented endpoint** through `NetBrainService.SendAsync` and `Invoke-NBApi`, checked against an embedded
  catalog of 256 endpoints across 18 NetBrain releases (ADR 0003).
- **Refusals** as `NetBrainApiException` with NetBrain's status code and a `Kind`, read from the reply body whether
  NetBrain answered with HTTP 200 or an HTTP error.
- **Sign-in** with a user login (local or external authentication server), a Token User token or OAuth client
  credentials; one sign-in per client, the working domain applied before first use, a single renewal when NetBrain ends
  the session, sign-out on dispose (ADR 0005).
- **The Community.NetBrain module**: 32 cmdlets, `-WhatIf` on every change, output and logs streamed on the pipeline
  thread, Ctrl+C honoured, sign-out on `Disconnect-NBServer`, `Remove-Module` and PowerShell's exit, and
  `-SessionPerCommand` for unattended jobs.
- **`docs/api-versions.md`** and **`docs/upstream-defects.md`**, generated from NetBrain's documentation at pinned commits.

### Changed from the earlier NetBrain.Api module

- Removing discovery seeds removes them (the earlier module added them); the privilege user name is sent under the field
  name NetBrain documents; discovery results read `telnetSSH` and `frontServerOrGroupId` as NetBrain's replies spell
  them; `-CertValidation $false` is honoured; tokens, headers and bodies are no longer logged.

### Known limitations

- Tested against a fake server only; no NetBrain server has run these tests yet.
