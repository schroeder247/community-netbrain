# This Source Code Form is subject to the terms of the Mozilla Public
# License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
@{
    RootModule           = 'Community.NetBrain.PowerShell.dll'
    ModuleVersion        = '0.1.0'
    GUID                 = '3e9f6c1a-8b2d-4f57-a6c4-1d0e7b95f2a8'
    Author               = 'Community NetBrain contributors'
    CompanyName          = 'Community NetBrain contributors'
    Copyright            = 'Copyright (c) 2026 Community NetBrain contributors'
    Description          = 'NetBrain from PowerShell: one service per NetBrain release family (8.x, R11, R12, R13), devices, groups, discovery, topology, and every documented endpoint through Invoke-NBApi. Provided "as is", without warranty of any kind: use at your own risk. This project is not affiliated with, endorsed by or sponsored by NetBrain Technologies, Inc. NetBrain is a trademark of NetBrain Technologies, Inc.'
    PowerShellVersion    = '7.6'
    CompatiblePSEditions = @('Core')
    CmdletsToExport      = @(
        'Add-NBDeviceGroupMember',
        'Add-NBDiscoverySeed',
        'Add-NBDomainUser',
        'Add-NBSiteDevice',
        'Add-NBTenantUser',
        'Add-NBUserDeviceAccessPolicy',
        'Connect-NBServer',
        'Copy-NBAutomationResource',
        'Disconnect-NBServer',
        'Export-NBMap',
        'Find-NBExternalGroup',
        'Get-NBApiEndpoint',
        'Get-NBBenchmarkResult',
        'Get-NBBenchmarkTaskRun',
        'Get-NBBenchmarkTaskStatus',
        'Get-NBConnection',
        'Get-NBDevice',
        'Get-NBDeviceAccessPolicy',
        'Get-NBDeviceAccessPolicyUser',
        'Get-NBDeviceAttribute',
        'Get-NBDeviceConfiguration',
        'Get-NBDeviceConnectedSwitchPort',
        'Get-NBDeviceData',
        'Get-NBDeviceDataTable',
        'Get-NBDeviceFrontServer',
        'Get-NBDeviceGroup',
        'Get-NBDeviceGroupMember',
        'Get-NBDeviceModule',
        'Get-NBDeviceSetting',
        'Get-NBDeviceTuneResult',
        'Get-NBDiscoveryResult',
        'Get-NBDiscoverySeed',
        'Get-NBDiscoveryTask',
        'Get-NBDiscoveryTaskStatus',
        'Get-NBDomain',
        'Get-NBDomainLicenseUsage',
        'Get-NBExternalAuthentication',
        'Get-NBInterface',
        'Get-NBLicenseTemplate',
        'Get-NBNeighbor',
        'Get-NBNetworkSetting',
        'Get-NBNetworkSettingDevice',
        'Get-NBOneIpEntry',
        'Get-NBPathCalculation',
        'Get-NBProductVersion',
        'Get-NBRole',
        'Get-NBSavedPath',
        'Get-NBSite',
        'Get-NBSiteDevice',
        'Get-NBSiteProperty',
        'Get-NBSystemLicense',
        'Get-NBTenant',
        'Get-NBTopologyBuildStatus',
        'Get-NBUser',
        'Get-NBUserUsageReport',
        'Invoke-NBApi',
        'Invoke-NBTrigger',
        'New-NBBenchmarkTask',
        'New-NBDeviceAccessPolicy',
        'New-NBDeviceAttributeDefinition',
        'New-NBDeviceGroup',
        'New-NBDiscoveryTask',
        'New-NBDomain',
        'New-NBExternalAuthentication',
        'New-NBNetworkSetting',
        'New-NBRole',
        'New-NBSite',
        'New-NBTenant',
        'New-NBUser',
        'Remove-NBBenchmarkTask',
        'Remove-NBDevice',
        'Remove-NBDeviceAccessPolicy',
        'Remove-NBDeviceAttributeDefinition',
        'Remove-NBDeviceGroup',
        'Remove-NBDeviceGroupMember',
        'Remove-NBDiscoverySeed',
        'Remove-NBDiscoveryTask',
        'Remove-NBDomain',
        'Remove-NBDomainUser',
        'Remove-NBExternalAuthentication',
        'Remove-NBMap',
        'Remove-NBNetworkSetting',
        'Remove-NBRole',
        'Remove-NBSite',
        'Remove-NBSiteDevice',
        'Remove-NBTenant',
        'Remove-NBUser',
        'Remove-NBUserDeviceAccessPolicy',
        'Resolve-NBGateway',
        'Set-NBBenchmarkTask',
        'Set-NBCliLoginCredential',
        'Set-NBDeviceAccessPolicy',
        'Set-NBDeviceApiServer',
        'Set-NBDeviceAttribute',
        'Set-NBDeviceBasicSetting',
        'Set-NBDeviceCliSetting',
        'Set-NBDeviceModuleAttribute',
        'Set-NBDeviceSnmpSetting',
        'Set-NBDomain',
        'Set-NBDomainProperty',
        'Set-NBExternalAuthentication',
        'Set-NBInterfaceAttribute',
        'Set-NBNetworkSetting',
        'Set-NBRole',
        'Set-NBSiteDevice',
        'Set-NBSiteDynamicSearch',
        'Set-NBSiteProperty',
        'Set-NBTenant',
        'Set-NBUser',
        'Set-NBUserDeviceAccessPolicy',
        'Start-NBBenchmarkTask',
        'Start-NBDeviceTune',
        'Start-NBDiscoveryTask',
        'Start-NBPathCalculation',
        'Start-NBTopologyBuild',
        'Stop-NBPathCalculation',
        'Sync-NBExternalUser'
    )
    AliasesToExport      = @(
        'Get-NBConnectedSwitchPort',
        'New-NBSession',
        'Set-NBSessionDomain'
    )
    FunctionsToExport    = @()
    VariablesToExport    = @()
    FormatsToProcess     = @('Community.NetBrain.format.ps1xml')
    PrivateData          = @{
        PSData = @{
            Prerelease = 'alpha1'
            Tags       = @('NetBrain', 'Network', 'Automation', 'PSEdition_Core', 'Windows', 'Linux', 'MacOS')
            LicenseUri = 'https://mozilla.org/MPL/2.0/'
            ProjectUri = 'https://github.com/schroeder247/community-netbrain'
        }
    }
}
