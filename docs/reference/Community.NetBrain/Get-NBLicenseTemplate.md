---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBLicenseTemplate.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBLicenseTemplate
---

# Get-NBLicenseTemplate

## SYNOPSIS

Gets the licence a new tenant, or a new domain of a tenant, can be given (R10.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBLicenseTemplate [[-Tenant] <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Every module and network technology with an amount of 0. Without -Tenant, the template for a new tenant; with it (by name or id, or tenants from Get-NBTenant through the pipeline), the template for a new domain of that tenant. Pass it to New-NBTenant or New-NBDomain with -License, and set amounts with -Module and -NetworkTechnology.

## EXAMPLES

### Example 1: See what a new tenant can be given

```powershell
Get-NBLicenseTemplate
```

### Example 2: See what a tenant's new domains can be given

```powershell
Get-NBTenant 'Initial Tenant' | Get-NBLicenseTemplate
```

## PARAMETERS

### -Connection

The connection to use: an object from Connect-NBServer, or its name. The current connection when left out.

```yaml
Type: Community.NetBrain.PowerShell.NetBrainConnection
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Session
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Tenant

The tenant whose new domains the template is for, by name or id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TenantId
- Id
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Tenant takes it from the pipeline by property name (Tenant, TenantId, Id).

## OUTPUTS

### Community.NetBrain.Tenants.NetBrainLicenseInfo

Represents the licence a tenant or domain holds.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
