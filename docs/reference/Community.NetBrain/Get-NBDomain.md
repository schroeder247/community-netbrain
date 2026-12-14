---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDomain.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDomain
---

# Get-NBDomain

## SYNOPSIS

Gets the domains of a tenant, or of every tenant the user can reach.

## SYNTAX

### __AllParameterSets

```
Get-NBDomain [[-Tenant] <string>] [-Name <string>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Pipe tenants from Get-NBTenant, or name one with -Tenant (name or id). -Name filters, wildcards allowed.

## EXAMPLES

### Example 1: List a tenant's domains

```powershell
Get-NBDomain -Tenant 'Initial Tenant'
```

### Example 2: List the domains of every tenant you can reach

```powershell
Get-NBTenant | Get-NBDomain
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

### -Name

The domain name; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
Aliases: []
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

The tenant, by name or id; every reachable tenant when left out.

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

### Community.NetBrain.Tenants.NetBrainDomain

Represents a domain of a tenant (`GET /V1/CMDB/Domains`).

## NOTES

## RELATED LINKS

- [New-NBDomain](New-NBDomain.md)
- [Remove-NBDomain](Remove-NBDomain.md)
- [Set-NBDomain](Set-NBDomain.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
