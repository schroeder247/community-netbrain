---
document type: module
Help Version: 1.0.0.0
HelpInfoUri: ''
Locale: en-US
Module Guid: 3e9f6c1a-8b2d-4f57-a6c4-1d0e7b95f2a8
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Community.NetBrain Module
---

# Community.NetBrain Module

## Description

NetBrain from PowerShell, 7.1 to R13: a command for every area of the NetBrain REST API, from devices, sites and paths to tenants, automation and plugins, and every documented endpoint through Invoke-NBApi. Provided "as is", without warranty of any kind: use at your own risk. This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a trademark of NetBrain Technologies, Inc.

## Community.NetBrain

### [Add-NBAamPath](Add-NBAamPath.md)

Adds a path to an AAM application (R12.1 and later).

### [Add-NBAdtColumn](Add-NBAdtColumn.md)

Adds static columns to a manual ADT (R12.1 and later).

### [Add-NBAdtRow](Add-NBAdtRow.md)

Adds rows to a manual ADT (R12.1 and later).

### [Add-NBDeviceGroupMember](Add-NBDeviceGroupMember.md)

Adds devices to a device group.

### [Add-NBDiscoverySeed](Add-NBDiscoverySeed.md)

Adds seed addresses to a discovery task.

### [Add-NBDomainUser](Add-NBDomainUser.md)

Gives users access to a domain, with their roles there.

### [Add-NBSiteDevice](Add-NBSiteDevice.md)

Adds devices to a leaf site.

### [Add-NBTenantUser](Add-NBTenantUser.md)

Gives users access to a tenant.

### [Add-NBUserDeviceAccessPolicy](Add-NBUserDeviceAccessPolicy.md)

Gives a user device access policies, beside those the user holds.

### [Connect-NBChangeTicket](Connect-NBChangeTicket.md)

Binds a ticketing system's ticket (such as a ServiceNow change) to a Change Management runbook.

### [Connect-NBServer](Connect-NBServer.md)

Connects to a NetBrain server and makes it the current connection.

### [Copy-NBAutomationResource](Copy-NBAutomationResource.md)

Shares automation resources of the working tenant with other tenants (R10.1 and later).

### [Disconnect-NBServer](Disconnect-NBServer.md)

Signs out of a NetBrain server and forgets the connection.

### [Export-NBChangeAnalysisReport](Export-NBChangeAnalysisReport.md)

Exports a Change Analysis report of what changed on devices between two times, and saves it (8.03 and later).

### [Export-NBMap](Export-NBMap.md)

Exports a map to a file.

### [Find-NBDevice](Find-NBDevice.md)

Finds devices whose names match a keyword, as NetBrain's search box does (R12 and later).

### [Find-NBExternalGroup](Find-NBExternalGroup.md)

Finds the user groups of an AD or LDAP server, through NetBrain (R12.3 and later).

### [Get-NBAamApplication](Get-NBAamApplication.md)

Gets an AAM application with the devices it runs on, by id or name (R12.1 and later).

### [Get-NBAamPath](Get-NBAamPath.md)

Gets an AAM application path, by id or by the application's and path's names (R12.1 and later).

### [Get-NBAamReport](Get-NBAamReport.md)

Gets the AAM report: how each application path's last verification went (R12.1 and later).

### [Get-NBAdtData](Get-NBAdtData.md)

Gets the rows of an ADT view added to TAF Lite, by its endpoint and pass key (R12 and later; needs a PA licence).

### [Get-NBAdtRow](Get-NBAdtRow.md)

Gets the rows of a manual ADT as objects, by the table's id or path (R12.1 and later).

### [Get-NBAdtTable](Get-NBAdtTable.md)

Gets a manual ADT (Automation Data Table) with its columns and rows, by id or path (R12.1 and later).

### [Get-NBApiEndpoint](Get-NBApiEndpoint.md)

Lists the endpoints NetBrain documents, and which release families document each.

### [Get-NBApiServer](Get-NBApiServer.md)

Gets the API servers configured in the domain: the third-party services NetBrain reads devices from, such as ServiceNow, AWS or Azure (R10.0a and later).

### [Get-NBAssessmentAsset](Get-NBAssessmentAsset.md)

Gets the Golden Assessment Library's assets: assessment features (AF) with their rules (AR), versions, status and relevant devices (R13.0.1 and later).

### [Get-NBAssessmentTask](Get-NBAssessmentTask.md)

Gets an Assessment Library analyze, generate or uninstall task's state (R13.0.1 and later).

### [Get-NBAuditLog](Get-NBAuditLog.md)

Gets NetBrain's audit log between two times: who did what, from where, in which module (8.03 and later).

### [Get-NBAwsAccount](Get-NBAwsAccount.md)

Gets AWS accounts in API Server Manager, all or by id, AWS account id or name (R10.0a and later).

### [Get-NBAzureAccount](Get-NBAzureAccount.md)

Gets Azure accounts in API Server Manager, all or by endpoint or name (R10.1 and later).

### [Get-NBBenchmarkResult](Get-NBBenchmarkResult.md)

Gets how a benchmark run went, device by device (R10.1 and later).

### [Get-NBBenchmarkTaskRun](Get-NBBenchmarkTaskRun.md)

Gets a benchmark task's runs.

### [Get-NBBenchmarkTaskStatus](Get-NBBenchmarkTaskStatus.md)

Gets a benchmark task's state.

### [Get-NBChangeSchedule](Get-NBChangeSchedule.md)

Gets a Change Management runbook's scheduled task (8.02 and later).

### [Get-NBChangeTask](Get-NBChangeTask.md)

Gets a Change Management task: its name, creator, approver, executor and execution id (R12.3 and later).

### [Get-NBChangeTaskExecution](Get-NBChangeTaskExecution.md)

Gets a Change Management execution's state, node by node: whether its changes and rollbacks succeeded (R12.3 and later).

### [Get-NBConnection](Get-NBConnection.md)

Lists this session's NetBrain connections.

### [Get-NBDataCenterStatus](Get-NBDataCenterStatus.md)

Gets the state of the data center the connected web API server belongs to: Active, Inactive, Activating, Deactivating (R12.3 and later).

### [Get-NBDevice](Get-NBDevice.md)

Gets devices from NetBrain's inventory, filtered by NetBrain.

### [Get-NBDeviceAccessPolicy](Get-NBDeviceAccessPolicy.md)

Gets the device access policies of the current domain, or those a user holds.

### [Get-NBDeviceAccessPolicyUser](Get-NBDeviceAccessPolicyUser.md)

Gets the users of the current domain who hold a device access policy.

### [Get-NBDeviceAttribute](Get-NBDeviceAttribute.md)

Gets a device's attributes as one object, one property per attribute.

### [Get-NBDeviceConfiguration](Get-NBDeviceConfiguration.md)

Gets a device's configuration as NetBrain last retrieved it.

### [Get-NBDeviceConnectedSwitchPort](Get-NBDeviceConnectedSwitchPort.md)

Gets the switch port an end system is connected to.

### [Get-NBDeviceData](Get-NBDeviceData.md)

Gets a device's configuration, a data table or a CLI command's output from the current baseline.

### [Get-NBDeviceDataTable](Get-NBDeviceDataTable.md)

Gets a device's data table from the current baseline, one object per row (R12.1 and later).

### [Get-NBDeviceFrontServer](Get-NBDeviceFrontServer.md)

Gets the front server that reaches a device.

### [Get-NBDeviceGroup](Get-NBDeviceGroup.md)

Gets device groups.

### [Get-NBDeviceGroupMember](Get-NBDeviceGroupMember.md)

Gets the hostnames of the devices in a device group.

### [Get-NBDeviceModule](Get-NBDeviceModule.md)

Gets a device's modules with their attributes.

### [Get-NBDeviceSetting](Get-NBDeviceSetting.md)

Gets the settings NetBrain reaches devices with: front server, locks, CLI, SNMP and API servers.

### [Get-NBDeviceTuneResult](Get-NBDeviceTuneResult.md)

Gets how tuning each device went: ping, Telnet/SSH, login, enable, what it found, and the log.

### [Get-NBDiscoveryLiveLog](Get-NBDiscoveryLiveLog.md)

Gets the live access log of each device a discovery task reached.

### [Get-NBDiscoveryResult](Get-NBDiscoveryResult.md)

Gets what a discovery task's last run found.

### [Get-NBDiscoverySeed](Get-NBDiscoverySeed.md)

Gets a discovery task's seed addresses.

### [Get-NBDiscoveryTask](Get-NBDiscoveryTask.md)

Gets discovery tasks.

### [Get-NBDiscoveryTaskStatus](Get-NBDiscoveryTaskStatus.md)

Gets a discovery task's state.

### [Get-NBDomain](Get-NBDomain.md)

Gets the domains of a tenant, or of every tenant the user can reach.

### [Get-NBDomainLicenseUsage](Get-NBDomainLicenseUsage.md)

Gets what domains use of their licences: nodes per module and network technology, and seats (R12 and later).

### [Get-NBDownloadLibrary](Get-NBDownloadLibrary.md)

Gets the NetBrain Download libraries visible in the domain, newest first (R13.0.1 and later).

### [Get-NBDownloadLibraryStatus](Get-NBDownloadLibraryStatus.md)

Gets whether an install or uninstall of a NetBrain Download library is running: Idle, Installing or Uninstalling (R13.0.1 and later).

### [Get-NBDownloadLibraryTask](Get-NBDownloadLibraryTask.md)

Gets a NetBrain Download library's tasks with their install state and prerequisites (R13.0.1 and later).

### [Get-NBEvent](Get-NBEvent.md)

Gets Event Console's events: the alerts Qapps, monitors, benchmarks and triggered diagnoses raise (8.0 and later).

### [Get-NBExternalAuthentication](Get-NBExternalAuthentication.md)

Gets an external authentication configuration: an AD or LDAP server, its groups and mappings (R12.3 and later).

### [Get-NBFile](Get-NBFile.md)

Gets the items of a folder in NetBrain's file tree: folders, maps, dashboards and uploaded files.

### [Get-NBFrontServer](Get-NBFrontServer.md)

Gets the Front Servers, whether each is registered and connected, and its tenant (R12.3 and later).

### [Get-NBFrontServerController](Get-NBFrontServerController.md)

Gets the Front Server Controllers, their groups and tenants, and whether each is connected (R12.3 and later).

### [Get-NBIncidentPortalTicket](Get-NBIncidentPortalTicket.md)

Gets a temporary Incident Portal access token, which opens an incident's portal without signing in (R10.1 and later).

### [Get-NBIncidentReport](Get-NBIncidentReport.md)

Gets the API Triggered Task Report: the incidents API triggers made (R11.1 and later).

### [Get-NBIntentResult](Get-NBIntentResult.md)

Gets a Network Intent's results: its status codes, CSV tables, the commands' raw data and its maps (R12 and later).

### [Get-NBInterface](Get-NBInterface.md)

Gets a device's interfaces with their attributes.

### [Get-NBLicenseTemplate](Get-NBLicenseTemplate.md)

Gets the licence a new tenant, or a new domain of a tenant, can be given (R10.1 and later).

### [Get-NBNeighbor](Get-NBNeighbor.md)

Gets devices' neighbor connections by topology.

### [Get-NBNetworkDefinition](Get-NBNetworkDefinition.md)

Gets the Network Definitions: the device type and driver NetBrain gives the devices in each address range (R12.3 and later).

### [Get-NBNetworkSetting](Get-NBNetworkSetting.md)

Gets network settings, with how many devices use each (R11.1 and later).

### [Get-NBNetworkSettingDevice](Get-NBNetworkSettingDevice.md)

Gets the devices that use a Telnet/SSH login, by hostname (R11.1 and later).

### [Get-NBNetworkSettingUsage](Get-NBNetworkSettingUsage.md)

Gets how many devices use a Telnet/SSH login, and which (R11.1a and later).

### [Get-NBOneIpEntry](Get-NBOneIpEntry.md)

Gets One-IP table rows: where addresses live and how they connect.

### [Get-NBPathCalculation](Get-NBPathCalculation.md)

Gets what a path calculation found, its hops, or its state.

### [Get-NBPlugin](Get-NBPlugin.md)

Gets a private plugin with its source files and full path, by id or path (R13).

### [Get-NBPluginLog](Get-NBPluginLog.md)

Gets a plugin run's whole log, oldest first (R13).

### [Get-NBPluginRun](Get-NBPluginRun.md)

Gets a plugin run's state (R13).

### [Get-NBPluginSchedule](Get-NBPluginSchedule.md)

Gets a scheduled plugin task: the plugins it runs, when, and its last run's id (R13).

### [Get-NBProductVersion](Get-NBProductVersion.md)

Gets the NetBrain release a server reports.

### [Get-NBRole](Get-NBRole.md)

Gets roles and the privileges they grant.

### [Get-NBSavedPath](Get-NBSavedPath.md)

Gets the paths saved in NetBrain's Path Browser (R10.1 and later).

### [Get-NBSite](Get-NBSite.md)

Gets a site, or every site under it.

### [Get-NBSiteDevice](Get-NBSiteDevice.md)

Gets the devices of a leaf site.

### [Get-NBSiteProperty](Get-NBSiteProperty.md)

Gets a site's properties (R11 and later).

### [Get-NBSystemLicense](Get-NBSystemLicense.md)

Gets the system's licence: module by module on R10.1 and later, licence nodes per tenant and domain on 8.02 to R10.0a.

### [Get-NBTafLiteTask](Get-NBTafLiteTask.md)

Gets a TAF Lite task's state and the Network Intents it ran, with their result ids once it is finished (R12 and later).

### [Get-NBTenant](Get-NBTenant.md)

Gets the tenants the signed-in user can reach.

### [Get-NBTopologyBuildStatus](Get-NBTopologyBuildStatus.md)

Gets a topology build task's state.

### [Get-NBTriggeredDiagnosisDefinition](Get-NBTriggeredDiagnosisDefinition.md)

Gets the Triggered Diagnosis definitions that can be triggered by hand, with the parameters each takes (TAF, R10.1 and later).

### [Get-NBTriggeredDiagnosisResult](Get-NBTriggeredDiagnosisResult.md)

Gets a TAF task's state and its Network Intents' results (R10.1 and later).

### [Get-NBTriggeredEvent](Get-NBTriggeredEvent.md)

Gets how NetBrain handled an event a third-party system sent it: whether it matched an event template, and the state of the task it started (8.02 and later).

### [Get-NBUser](Get-NBUser.md)

Gets NetBrain user accounts.

### [Get-NBUserUsageReport](Get-NBUserUsageReport.md)

Gets how NetBrain's users used it: a line per user, or with -UserName a line per session of one user.

### [Import-NBAamPath](Import-NBAamPath.md)

Adds many paths, to applications named by name, in one call (R12.1 and later).

### [Install-NBDownloadLibrary](Install-NBDownloadLibrary.md)

Installs a NetBrain Download library into the domain, or some of its tasks, with each task's default install variables (R13.0.1 and later).

### [Invoke-NBApi](Invoke-NBApi.md)

Calls any NetBrain endpoint and writes the reply as objects.

### [Invoke-NBTrigger](Invoke-NBTrigger.md)

Triggers a diagnosis through a NetBrain API stub and writes the map it opened.

### [Lock-NBAdtTable](Lock-NBAdtTable.md)

Locks a manual ADT against changes, with a password or without, or changes its lock (R12.1 and later).

### [Move-NBTenant](Move-NBTenant.md)

Moves tenants, with their Front Servers, to another Front Server Controller or group (R12 and later).

### [New-NBAamApplication](New-NBAamApplication.md)

Creates an AAM application with the devices it runs on (R12.1 and later).

### [New-NBAdtTable](New-NBAdtTable.md)

Creates a manual ADT (Automation Data Table) with static columns (R12.1 and later).

### [New-NBAwsAccount](New-NBAwsAccount.md)

Adds an AWS account to API Server Manager, key-based or role-based (R10.0a and later).

### [New-NBBenchmarkTask](New-NBBenchmarkTask.md)

Creates a benchmark task.

### [New-NBChangeSchedule](New-NBChangeSchedule.md)

Schedules an approved Change Management runbook to run (8.02 and later).

### [New-NBChangeTask](New-NBChangeTask.md)

Creates a Change Management task: the devices, the change and rollback scripts, and the runbook template (R12.3 and later).

### [New-NBDeviceAccessPolicy](New-NBDeviceAccessPolicy.md)

Creates a device access policy in the current domain.

### [New-NBDeviceAttributeDefinition](New-NBDeviceAttributeDefinition.md)

Adds a customized attribute to NetBrain's device schema: of devices, of one kind of interface, or of modules.

### [New-NBDeviceGroup](New-NBDeviceGroup.md)

Creates a device group.

### [New-NBDiscoveryTask](New-NBDiscoveryTask.md)

Creates a scheduled discovery task.

### [New-NBDomain](New-NBDomain.md)

Creates a domain in a tenant.

### [New-NBExternalAuthentication](New-NBExternalAuthentication.md)

Creates an external authentication configuration: an AD or LDAP server NetBrain signs users in against (R12.3 and later).

### [New-NBNetworkDefinition](New-NBNetworkDefinition.md)

Creates a Network Definition: a device type and driver for the devices in an address range (R12.3 and later).

### [New-NBNetworkSetting](New-NBNetworkSetting.md)

Adds a network setting: a Telnet/SSH login, privilege login, SNMP credential, jump box or SSH private key.

### [New-NBRole](New-NBRole.md)

Creates a role.

### [New-NBSite](New-NBSite.md)

Creates sites.

### [New-NBTenant](New-NBTenant.md)

Creates a tenant.

### [New-NBTriggeredEvent](New-NBTriggeredEvent.md)

Sends a third-party ticket to NetBrain as an event, which NetBrain matches against its event templates to start a task (8.02 and later).

### [New-NBUser](New-NBUser.md)

Creates a NetBrain user account.

### [Remove-NBAamApplication](Remove-NBAamApplication.md)

Deletes an AAM application (R12.1 and later).

### [Remove-NBAamPath](Remove-NBAamPath.md)

Deletes AAM application paths: one by id, or an application's paths by name (R12.1 and later).

### [Remove-NBAdtColumn](Remove-NBAdtColumn.md)

Deletes a column of a manual ADT, with its values in every row (R12.1 and later).

### [Remove-NBAdtRow](Remove-NBAdtRow.md)

Deletes the rows of a manual ADT that match a condition (R12.1 and later).

### [Remove-NBAdtTable](Remove-NBAdtTable.md)

Deletes a manual ADT, by id or path (R12.1 and later).

### [Remove-NBAwsAccount](Remove-NBAwsAccount.md)

Deletes an AWS account from API Server Manager (R10.0a and later).

### [Remove-NBBenchmarkTask](Remove-NBBenchmarkTask.md)

Deletes a benchmark task.

### [Remove-NBChangeSchedule](Remove-NBChangeSchedule.md)

Deletes a Change Management runbook's scheduled task, unless it is running (8.02 and later).

### [Remove-NBChangeTask](Remove-NBChangeTask.md)

Deletes a Change Management task (R12.3 and later).

### [Remove-NBDevice](Remove-NBDevice.md)

Deletes devices from NetBrain's inventory.

### [Remove-NBDeviceAccessPolicy](Remove-NBDeviceAccessPolicy.md)

Deletes a device access policy of the current domain.

### [Remove-NBDeviceAttributeDefinition](Remove-NBDeviceAttributeDefinition.md)

Removes a customized attribute from NetBrain's device schema: of devices, of one kind of interface, or of modules.

### [Remove-NBDeviceGroup](Remove-NBDeviceGroup.md)

Deletes a device group.

### [Remove-NBDeviceGroupMember](Remove-NBDeviceGroupMember.md)

Removes devices from a device group.

### [Remove-NBDiscoverySeed](Remove-NBDiscoverySeed.md)

Removes seed addresses from a discovery task.

### [Remove-NBDiscoveryTask](Remove-NBDiscoveryTask.md)

Deletes a discovery task.

### [Remove-NBDomain](Remove-NBDomain.md)

Deletes a domain.

### [Remove-NBDomainUser](Remove-NBDomainUser.md)

Takes users' access to a domain away.

### [Remove-NBEvent](Remove-NBEvent.md)

Deletes Event Console events (8.0 and later).

### [Remove-NBExternalAuthentication](Remove-NBExternalAuthentication.md)

Deletes an external authentication configuration (R12.3 and later).

### [Remove-NBMap](Remove-NBMap.md)

Deletes a map.

### [Remove-NBNetworkDefinition](Remove-NBNetworkDefinition.md)

Deletes a Network Definition (R12.3 and later).

### [Remove-NBNetworkSetting](Remove-NBNetworkSetting.md)

Deletes a network setting named by its kind and alias.

### [Remove-NBRole](Remove-NBRole.md)

Deletes a role.

### [Remove-NBSite](Remove-NBSite.md)

Deletes sites, and every site under them.

### [Remove-NBSiteDevice](Remove-NBSiteDevice.md)

Removes devices from a site.

### [Remove-NBTechInstance](Remove-NBTechInstance.md)

Deletes the data NetBrain discovered from a cloud or controller instance, such as an AWS account (R10 and later).

### [Remove-NBTenant](Remove-NBTenant.md)

Deletes a tenant and its domains.

### [Remove-NBUser](Remove-NBUser.md)

Deletes a NetBrain user account.

### [Remove-NBUserDeviceAccessPolicy](Remove-NBUserDeviceAccessPolicy.md)

Takes device access policies from a user.

### [Resolve-NBFolder](Resolve-NBFolder.md)

Resolves a folder's path in NetBrain's file tree, such as Public/OpenTopo, to its id (R11.1b and later).

### [Resolve-NBGateway](Resolve-NBGateway.md)

Gets the gateways NetBrain resolves for a path's source.

### [Save-NBDownload](Save-NBDownload.md)

Saves a file NetBrain offers through a download ticket, such as a Network Intent's zipped results (R12 and later).

### [Save-NBFile](Save-NBFile.md)

Downloads a file, or a whole folder, from NetBrain's file tree (R11.1b and later).

### [Set-NBAamApplication](Set-NBAamApplication.md)

Updates an AAM application: its name, description and devices (R12.1 and later).

### [Set-NBAamPath](Set-NBAamPath.md)

Updates an AAM application path (R12.1 and later).

### [Set-NBAdtRow](Set-NBAdtRow.md)

Updates the rows of a manual ADT that match a condition (R12.1 and later).

### [Set-NBApiServerCredential](Set-NBApiServerCredential.md)

Changes the user name and password NetBrain signs in to an API server with (8.02 and later).

### [Set-NBAwsAccount](Set-NBAwsAccount.md)

Changes an AWS account's access key id, secret access key, or both (R10.0a and later).

### [Set-NBAzureAccount](Set-NBAzureAccount.md)

Changes which virtual networks discovery leaves out of, or takes in from, an Azure account (R10.1 and later).

### [Set-NBBenchmarkTask](Set-NBBenchmarkTask.md)

Changes a benchmark task.

### [Set-NBChangeApproval](Set-NBChangeApproval.md)

Passes a ticket's approval state on to its Change Management runbook.

### [Set-NBChangeSchedule](Set-NBChangeSchedule.md)

Moves a Change Management runbook's scheduled task, while it is waiting (8.02 and later).

### [Set-NBCliLoginCredential](Set-NBCliLoginCredential.md)

Changes a CLI account's password in every Telnet/SSH login that uses it (R12 and later).

### [Set-NBDataCenterStatus](Set-NBDataCenterStatus.md)

Activates or deactivates the data center the connected web API server belongs to (R12 and later).

### [Set-NBDeviceAccessPolicy](Set-NBDeviceAccessPolicy.md)

Changes a device access policy of the current domain.

### [Set-NBDeviceApiServer](Set-NBDeviceApiServer.md)

Sets the API server a device uses through an API plugin, or takes it away.

### [Set-NBDeviceAttribute](Set-NBDeviceAttribute.md)

Sets one attribute of a device.

### [Set-NBDeviceBasicSetting](Set-NBDeviceBasicSetting.md)

Changes a device's front server, locks or live status.

### [Set-NBDeviceCliSetting](Set-NBDeviceCliSetting.md)

Changes how NetBrain reaches a device's CLI: mode, protocol, port, credentials, jump boxes, prompts and time-out.

### [Set-NBDeviceModuleAttribute](Set-NBDeviceModuleAttribute.md)

Sets one attribute of a device's module.

### [Set-NBDeviceSnmpSetting](Set-NBDeviceSnmpSetting.md)

Changes how NetBrain polls a device's SNMP: version, port, community strings or SNMPv3 credential, CPU and memory OIDs, and another management IP to poll on.

### [Set-NBDomain](Set-NBDomain.md)

Sets the tenant and domain a connection works in.

### [Set-NBDomainProperty](Set-NBDomainProperty.md)

Changes a domain's name, description or licence.

### [Set-NBEvent](Set-NBEvent.md)

Acknowledges or closes Event Console events, or both (8.0 and later).

### [Set-NBExternalAuthentication](Set-NBExternalAuthentication.md)

Changes an external authentication configuration (R12.3 and later).

### [Set-NBInterfaceAttribute](Set-NBInterfaceAttribute.md)

Sets one attribute of an interface.

### [Set-NBItSystemDataModel](Set-NBItSystemDataModel.md)

Creates an Integrated IT System data model, or merges it into the one of that name (TAF, R10.1 and later).

### [Set-NBNetworkDefinition](Set-NBNetworkDefinition.md)

Updates a Network Definition: its device type, driver and address range (R12.3 and later).

### [Set-NBNetworkSetting](Set-NBNetworkSetting.md)

Changes a network setting named by its kind and alias.

### [Set-NBPlugin](Set-NBPlugin.md)

Creates a private plugin from local files, or updates the one with -Id (R13).

### [Set-NBPluginSchedule](Set-NBPluginSchedule.md)

Creates a scheduled plugin task, or updates the one with -Id (R13).

### [Set-NBRole](Set-NBRole.md)

Changes a role: its name, description or privileges.

### [Set-NBSiteDevice](Set-NBSiteDevice.md)

Replaces the devices of a leaf site.

### [Set-NBSiteDynamicSearch](Set-NBSiteDynamicSearch.md)

Sets a leaf site's dynamic search criteria (R11.1a and later).

### [Set-NBSiteProperty](Set-NBSiteProperty.md)

Sets a site's properties (R11 and later).

### [Set-NBTenant](Set-NBTenant.md)

Changes a tenant's name, description or licence.

### [Set-NBUser](Set-NBUser.md)

Changes a NetBrain user account.

### [Set-NBUserDeviceAccessPolicy](Set-NBUserDeviceAccessPolicy.md)

Gives a user exactly these device access policies, in place of those the user holds.

### [Start-NBAssessmentAnalysis](Start-NBAssessmentAnalysis.md)

Analyzes which devices the Golden Assessment Library's assets apply to, on the live network (R13.0.1 and later).

### [Start-NBAssessmentGeneration](Start-NBAssessmentGeneration.md)

Installs the Golden Assessment Library's assets into the domain and generates golden assets from them, on the live network (R13.0.1 and later).

### [Start-NBBenchmarkTask](Start-NBBenchmarkTask.md)

Runs a benchmark task now.

### [Start-NBChangeTask](Start-NBChangeTask.md)

Runs a Change Management task now (R12.3 and later).

### [Start-NBDeviceTune](Start-NBDeviceTune.md)

Tunes devices' access: has NetBrain try reaching them by ping, SNMP, CLI login and enable mode with its network settings.

### [Start-NBDiscoveryTask](Start-NBDiscoveryTask.md)

Runs a discovery task now.

### [Start-NBPathCalculation](Start-NBPathCalculation.md)

Calculates the path between two addresses.

### [Start-NBPlugin](Start-NBPlugin.md)

Runs a plugin once, as Debug Run does (R13).

### [Start-NBTafLiteTask](Start-NBTafLiteTask.md)

Runs the Network Intent columns of an ADT view added to TAF Lite, by its endpoint and pass key (R12 and later; needs a PA licence).

### [Start-NBTopologyBuild](Start-NBTopologyBuild.md)

Builds the layer 2 or layer 3 topology of every device in the domain.

### [Start-NBTriggeredDiagnosis](Start-NBTriggeredDiagnosis.md)

Triggers a NetBrain diagnosis from a third-party event (TAF, R10.1 and later): by incident type, a Triggered Diagnosis named by hand, or an incident type's diagnosis run directly.

### [Stop-NBPathCalculation](Stop-NBPathCalculation.md)

Stops a running path calculation.

### [Sync-NBExternalUser](Sync-NBExternalUser.md)

Brings NetBrain's accounts in line with the users of its AD and LDAP authentication servers (R11.1a and later).

### [Test-NBPermission](Test-NBPermission.md)

Tests whether the signed-in user holds NetBrain privileges (R10.1 and later).

### [Uninstall-NBAssessmentAsset](Uninstall-NBAssessmentAsset.md)

Uninstalls installed assessment assets from the domain (R13.0.1 and later).

### [Uninstall-NBDownloadLibrary](Uninstall-NBDownloadLibrary.md)

Uninstalls a NetBrain Download library's installed tasks, or some of them, from the domain (R13.0.1 and later).

### [Unlock-NBAdtTable](Unlock-NBAdtTable.md)

Unlocks a manual ADT (R12.1 and later).

### [Update-NBIncident](Update-NBIncident.md)

Posts a third-party event's message to an existing NetBrain incident (TAF, R10.1 and later).

### [Watch-NBAuditLog](Watch-NBAuditLog.md)

Follows NetBrain's audit log live: writes each entry as it is written, once (8.03 and later).

### [Watch-NBBenchmark](Watch-NBBenchmark.md)

Follows a benchmark task's runs live: writes each run when it starts and again when its state changes, scheduled runs included.

### [Watch-NBDiscovery](Watch-NBDiscovery.md)

Follows a discovery task live: its state, each device's access log line by line, and what each run found, failures flagged.

### [Watch-NBEvent](Watch-NBEvent.md)

Follows Event Console live: writes each event as it appears, and again when its count, acknowledgement or state changes (8.0 and later).

### [Watch-NBPluginLog](Watch-NBPluginLog.md)

Follows a plugin run's log live: writes each entry as the run writes it, and ends when the run ends (R13).

