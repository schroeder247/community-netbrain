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
        'Add-NBSiteDevice',
        'Connect-NBServer',
        'Disconnect-NBServer',
        'Export-NBMap',
        'Get-NBApiEndpoint',
        'Get-NBBenchmarkResult',
        'Get-NBBenchmarkTaskRun',
        'Get-NBBenchmarkTaskStatus',
        'Get-NBConnection',
        'Get-NBDevice',
        'Get-NBDeviceAttribute',
        'Get-NBDeviceConfiguration',
        'Get-NBDeviceConnectedSwitchPort',
        'Get-NBDeviceData',
        'Get-NBDeviceDataTable',
        'Get-NBDeviceFrontServer',
        'Get-NBDeviceGroup',
        'Get-NBDeviceGroupMember',
        'Get-NBDeviceModule',
        'Get-NBDiscoveryResult',
        'Get-NBDiscoverySeed',
        'Get-NBDiscoveryTask',
        'Get-NBDiscoveryTaskStatus',
        'Get-NBDomain',
        'Get-NBInterface',
        'Get-NBNeighbor',
        'Get-NBOneIpEntry',
        'Get-NBPathCalculation',
        'Get-NBProductVersion',
        'Get-NBSavedPath',
        'Get-NBSite',
        'Get-NBSiteDevice',
        'Get-NBSiteProperty',
        'Get-NBTenant',
        'Get-NBTopologyBuildStatus',
        'Invoke-NBApi',
        'Invoke-NBTrigger',
        'New-NBBenchmarkTask',
        'New-NBDeviceAttributeDefinition',
        'New-NBDeviceGroup',
        'New-NBDiscoveryTask',
        'New-NBSite',
        'Remove-NBBenchmarkTask',
        'Remove-NBDevice',
        'Remove-NBDeviceAttributeDefinition',
        'Remove-NBDeviceGroup',
        'Remove-NBDeviceGroupMember',
        'Remove-NBDiscoverySeed',
        'Remove-NBDiscoveryTask',
        'Remove-NBMap',
        'Remove-NBSite',
        'Remove-NBSiteDevice',
        'Resolve-NBGateway',
        'Set-NBBenchmarkTask',
        'Set-NBDeviceAttribute',
        'Set-NBDeviceModuleAttribute',
        'Set-NBDomain',
        'Set-NBInterfaceAttribute',
        'Set-NBSiteDevice',
        'Set-NBSiteDynamicSearch',
        'Set-NBSiteProperty',
        'Start-NBBenchmarkTask',
        'Start-NBDiscoveryTask',
        'Start-NBPathCalculation',
        'Start-NBTopologyBuild',
        'Stop-NBPathCalculation'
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
