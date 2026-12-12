---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBSystemLicense.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBSystemLicense
---

# Get-NBSystemLicense

## SYNOPSIS

Gets the system's licence: module by module on R10.1 and later, licence nodes per tenant and domain on 8.02 to R10.0a.

## SYNTAX

### __AllParameterSets

```
Get-NBSystemLicense [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

On R10.1 and later, each module's and network technology's most amount (MaximumAmount), the amount left to assign to tenants (AvailableAmount) and its status. On 8.02 to R10.0a, the system's licence nodes and each tenant's and domain's share: a tenant's used nodes are those assigned to its domains, and only a domain's used nodes are nodes in use.

## EXAMPLES

### Example 1: See the system's licence

On R10.1 and later, writes each module's and network technology's amounts; on 8.02 to R10.0a, the licence nodes per tenant and domain.

```powershell
Get-NBSystemLicense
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### Community.NetBrain.Tenants.NetBrainLicenseInfo

Represents the licence a tenant or domain holds.

### Community.NetBrain.Tenants.NetBrainLicenseNodes

Represents the 8.x family's licence nodes (License Node Information, 8.02 to R10.0a): the system's total, and each tenant's and domain's share of it.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
