<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. If a copy of the MPL was not distributed with this
file, You can obtain one at https://mozilla.org/MPL/2.0/.
SPDX-FileCopyrightText: 2026 Community NetBrain contributors
SPDX-License-Identifier: MPL-2.0 -->
# Changelog

All notable changes are recorded here, in the [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format; versions
follow [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Breaking

These follow ADR 0009 (docs/adr/0009-typed-bcl-fluent-api.md) and break 0.1.0-alpha.1 callers.

- **Values have the BCL's types**: addresses are `IPAddress`, MACs `PhysicalAddress`, networks `IPNetwork`, moments
  `DateTimeOffset`, days `DateOnly`, times of day `TimeOnly` and durations `TimeSpan`, on records, method parameters and
  cmdlet parameters alike; site paths are `NetBrainSitePath` and interface addresses `NetBrainInterfaceAddress`. A reply
  value that does not parse reads as `null`; moments are written in UTC with `Z`. Ids and host-or-address fields stay
  `string`.
- **Documented value sets are extensible enums** (readonly structs over NetBrain's text) that compare ignoring case; an
  empty one means none.
- **Every public record is nominal**: positional constructors are gone. Build records with object initializers in C#
  and hashtables in PowerShell; a record read from JSON has no `required` member.
- **`GetAsync` throws `NetBrainNotFoundException`** where it answered `null`; `FindAsync` beside it answers `null`.
- **`AddNetBrainClient` returns an `INetBrainClientBuilder`**, whose `With…` verbs are extension members shared by the
  standalone builder; options are validated (`NetBrainClientOptionsValidator`), at start-up when asked.
- **Verbs mean what the BCL's do**: `ListAsync` is `GetAllAsync` (Interfaces and Modules: `GetNamesAsync`; Files:
  `GetAllByPathAsync`; Tenants: `GetDomainsAsync`; network settings: `GetTelnetLoginsAsync`); Audit Logs and Network
  Definitions stream through `EnumerateAsync`; `DataCenter.SwitchAsync(bool)` is `ActivateAsync` and
  `DeactivateAsync`; submit-only `RunAsync` and `ExecuteAsync` are `StartAsync` (Plugins, a plugin, TAF Lite, Change
  Management) and `ExecuteAndWaitAsync` is `RunAndWaitAsync`; `ExternalAuthentication.SaveAsync` is `SetAsync`;
  `NetworkSettings.AddAsync` and `ApiServers.AddAwsAccountAsync` are `CreateAsync` and `CreateAwsAccountAsync`;
  `ApiServers.GetApiServersAsync` is `GetAllAsync` and `SetCredentialAsync` `UpdateCredentialAsync`;
  `AssignUserPoliciesAsync`, `SetUserPoliciesAsync`, `AssignDomainUsersAsync` and `AssignUsersAsync` are
  `AddUserPoliciesAsync`, `ReplaceUserPoliciesAsync`, `AddDomainUsersAsync` and `AddUsersAsync`.
- **Request and result types say so**: `NetBrainTafLiteRunRequest`, `NetBrainAssessmentUninstallRequest`,
  `NetBrainDownloadUninstallResult`, `NetBrainAdtTableDefinition` and `NetBrainChangeExecutionStatus` replace
  `NetBrainTafLiteRun`, `NetBrainAssessmentUninstall`, `NetBrainDownloadUninstall`, `NetBrainAdtNewTable` and
  `NetBrainChangeTaskStatus`.
- **Booleans read as statements**: `Enabled` (discovery tasks, licence items), `HasEndDate` (plugin schedules),
  `IsCompleted` (benchmark runs, assessment tasks, change analysis exports), `ContinueWhenDeniedByAcl`,
  `ContinueWhenDeniedByPolicy` and `L3ActivePath` (AAM path options, and the AAM cmdlets' -Option keys) and
  `LiveUsesBaselineConfig`; NetBrain's field names on the wire are unchanged.
- **Writes never answer a `bool`**: Network Definition and Data Center writes that NetBrain answers with
  `success: false` throw `NetBrainApiException`, and the cmdlets report a `NetBrainRefused` error instead of
  `NetBrainUnsuccessful`.
- **A licence lists its modules once**, in `Modules`, whichever field the server used; `Module` and `AllModules` are
  gone.
- **`NetBrainClient.SetWorkingDomainAsync` takes a tenant name and an optional domain name**, looked up once (an id
  still matches first); `SetWorkingDomainIdAsync` takes ids without a lookup.
- **`NetBrainPathRequest.SourceGateway` is optional**: left out, `StartAsync` and `RunAndWaitAsync` use the first gateway
  NetBrain resolves for the source, and log which.
- **The endpoint catalog is the list itself**: `NetBrainEndpointCatalog` is an `IReadOnlyList<NetBrainEndpoint>`, its
  `Endpoints` property is gone, and `For(release)` returns a catalog.
- **Device search streams every match**: `Search.SearchDevicesAsync(keyword, limit, index)` is
  `EnumerateDevicesAsync(keyword)`, an `IAsyncEnumerable<string>` (use `Take` and `Skip`), and
  `ExternalAuthentication.SearchGroupsAsync` is `EnumerateGroupsAsync`; `Find-NBDevice` writes every match, with `-First`
  and `-Skip` in place of `-Limit` and `-Index`.
- **`Get-NBAdtData` reads every page** unless `-PageNumber` names one.
- **Schedules**: plugin frequencies take times of day as `TimeOnly` and name their arguments as discovery schedules do
  (`Monthly(dayOfMonth, months, at)`); every `params` parameter and the schedules' day and month lists are arrays, which
  PowerShell binds. `Set-NBPluginSchedule -At` takes times of day: text such as `'08:00'` binds, a `TimeSpan` no longer
  does.

### Added

- **Hosting**: `AddNetBrainClient(name)` with `Bind(IConfiguration)`, validated options and `ValidateOnStart`, metrics
  on the `Community.NetBrain` meter (request duration, sign-ins, active sessions) and a health check
  (`AddHealthChecks().AddNetBrain()`); docs/guides/dotnet/host.md.
- **Handles**: `client.Devices["core1"]`, `Sites["My Network/HQ"]` and a handle for each object read by key, made
  without a call, with `GetAsync`, `FindAsync` and the object's own calls.
- **Lookups by name**: `Tenants.GetByNameAsync` and `FindByNameAsync`, and a tenant's domains by name
  (`GetDomainByNameAsync`, `FindDomainByNameAsync`, also on the tenant handle); the module's tenant and domain lookups
  use them.
- **Paths without a gateway lookup**: `Paths.ResolveGatewaysAsync(source)`, `StartAsync(source, destination)` and, from
  R11, `RunAndWaitAsync(source, destination)`; `Sites.BeginTransactionAsync(cancellationToken)`.
- **Streams and collections**: `Topology.EnumerateNeighborsAsync` beside `GetNeighborsAsync`, and the R12 device table
  rows and TAF Lite ADT rows through `EnumerateTableRowsAsync` and `EnumerateAdtRowsAsync`, each stopping on a short,
  empty or repeated page (`Get-NBNeighbor`, `Get-NBDeviceDataTable -PageSize` and `Get-NBAdtData` stream them); a
  device's attributes are an `IReadOnlyDictionary<string, JsonElement>`, ignoring case; `Maps.ExportAsync` writes to a
  `Stream`, and `Export-NBMap` leaves no file when NetBrain refuses.
- **Start and wait in one call**: the assessment library's `AnalyzeAndWaitAsync`, `GenerateAndWaitAsync` and
  `UninstallAndWaitAsync`, the download libraries' `InstallAndWaitAsync` and `UninstallAndWaitAsync`, and Triggered
  Automation's `TriggerAndWaitAsync`, `TriggerManuallyAndWaitAsync` and `RunDiagnosisAndWaitAsync`.
- **Durations in the module**: every wait, timeout, time limit and time to live takes `90s`, `30m`, `1h 30m`,
  `00:30:00` or a bare number in the parameter's unit, and checks its range when bound; the old `…Sec`, `…Minutes` and
  `…Hours` names stay as aliases.
- **Records from hashtables**: every cmdlet parameter that takes a record builds it from a hashtable, nested records
  and lists included, refusing a misspelt key and naming a required one left out; `Invoke-NBTrigger -Map` takes
  `@{ Mode = 'MultipleDevices'; Devices = 'core1', 'core2' }` and makes the map its `Mode` names.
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
  live, reads the execution of each Define Change node, and `RunAndWaitAsync` follows it to the end. Cmdlets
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

- **Every file states its license the REUSE way** ([REUSE 3.3](https://reuse.software/spec-3.3/)): the MPL's Exhibit A
  notice word for word, with `SPDX-FileCopyrightText` and `SPDX-License-Identifier` lines; `REUSE.toml` covers the
  files that take no comment, `LICENSES/` holds each license text, and `reuse lint` is a CI gate. The old header put
  the SPDX identifier mid-line, where SPDX tools don't read it: `reuse lint` found license information in none of the
  files.
- **Legal notices**: docs/LEGAL.md explains the license, the third-party components, NetBrain's documentation, the
  trademark notice and the disclaimer of warranty (with the MPL's sections 6 and 7 verbatim); the trademark notice
  names the NetBrain marks the project uses (NetBrain, Qapp, Smart CLI); the about topic, README, package and module
  carry the warranty and trademark notices; CONTRIBUTING.md states the license of contributions; the module's
  `LicenseUri` is the repository's LICENSE.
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

- **The module carries the licenses of what it ships**: its folder holds `LICENSE` and `THIRD-PARTY-NOTICES.md`, which
  now reproduces the MIT and BSD-3-Clause texts and the notices the 33 Microsoft.Extensions, Polly and RateLimiting
  assemblies carry, as their licenses require; `tools/update-notices.py` renders it from what the module ships and CI
  checks it. The NuGet package carries `LICENSE` beside the notices.
- **The help's schedule examples run**: PowerShell could not bind `Daily(1, '02:30')` to a C# `params` collection.
- **A site piped by property name** binds its typed path, not the whole site's text.
- **Tune results and audit logs stop on a repeated first page**, which looped for ever.
- **The module paces its output**: a producer waits once 100 objects are queued for the pipeline.
- **Records are checked before they are sent**: a table attribute's columns, a benchmark plugin stage and its plugins,
  and a Qapp's parameters each need a name.
- **Help** lists only the input types the parameters bind, drops a removed parameter's section, and its notes and
  examples use the duration parameters.
- **The OneIp view shows a MAC with colons.**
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
  as `/{user}/NetBrain`; an unknown name is `NetBrainNotFoundException`, a name several servers share is NetBrain's own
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
