---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/New-NBTenant.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: New-NBTenant
---

# New-NBTenant

## SYNOPSIS

Creates a tenant.

## SYNTAX

### __AllParameterSets

```
New-NBTenant [-Name] <string> [-Description <string>] [-Module <IDictionary>]
 [-NetworkTechnology <IDictionary>] [-License <NetBrainLicenseInfo>] [-MaximumNodes <int>]
 [-TenantDataServer <string[]>] [-TenantDataReplicaSet <string>]
 [-TenantDataCredential <pscredential>] [-LiveDataServer <string[]>] [-LiveDataReplicaSet <string>]
 [-LiveDataCredential <pscredential>] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

From R10.1 NetBrain requires a licence per module: -Module @{ Foundation = 100 }, with -NetworkTechnology @{ 'Cisco ACI' = 5 } where needed, or a whole licence with -License (Get-NBLicenseTemplate answers one to fill in). Up to R10.0a it requires a node count instead, -MaximumNodes. Writes the new tenant, with the id NetBrain gave it.

## EXAMPLES

### Example 1: Create a tenant with a licence per module (R10.1 and later)

```powershell
New-NBTenant Lab -Module @{ Foundation = 100; 'Change Management' = 10 } -Description 'Test lab'
```

### Example 2: Create a tenant from the licence template

```powershell
New-NBTenant Staging -License (Get-NBLicenseTemplate) -Module @{ Foundation = 20 }
```

### Example 3: Create a tenant with a node count (8.x)

```powershell
New-NBTenant Lab -MaximumNodes 1000
```

## PARAMETERS

### -Confirm

Asks for confirmation before each change.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases:
- cf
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

### -Description

The description.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -License

A whole licence, such as one from Get-NBLicenseTemplate; -Module and -NetworkTechnology change its amounts (R10.1 and later).

```yaml
Type: Community.NetBrain.Tenants.NetBrainLicenseInfo
DefaultValue: ''
SupportsWildcards: false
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

### -LiveDataCredential

The MongoDB user and password of the tenant's live data database.

```yaml
Type: System.Management.Automation.PSCredential
DefaultValue: ''
SupportsWildcards: false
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

### -LiveDataReplicaSet

The replica set of the tenant's live data database.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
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

### -LiveDataServer

The MongoDB servers of the tenant's own live data database (R10.1 and later).

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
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

### -MaximumNodes

The licence nodes the tenant may use (7.1 to R10.0a).

```yaml
Type: System.Nullable`1[System.Int32]
DefaultValue: ''
SupportsWildcards: false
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

### -Module

The licence amount per module, such as @{ Foundation = 100; 'Change Management' = 10 } (R10.1 and later).

```yaml
Type: System.Collections.IDictionary
DefaultValue: ''
SupportsWildcards: false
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

### -Name

The tenant's name: 2 to 20 characters.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TenantName
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -NetworkTechnology

The licence amount per network technology, such as @{ 'Cisco ACI' = 5; vCenter = 2 } (R10.1 and later).

```yaml
Type: System.Collections.IDictionary
DefaultValue: ''
SupportsWildcards: false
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

### -TenantDataCredential

The MongoDB user and password of the tenant's data database.

```yaml
Type: System.Management.Automation.PSCredential
DefaultValue: ''
SupportsWildcards: false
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

### -TenantDataReplicaSet

The replica set of the tenant's data database.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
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

### -TenantDataServer

The MongoDB servers of the tenant's own data database, when not the system's (R10.1 and later).

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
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

### -WhatIf

Shows what the command would change, without changing it.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases:
- wi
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

### System.String

-Name takes it from the pipeline by property name (Name, TenantName). -Description takes it from the pipeline by property name (Description).

## OUTPUTS

### Community.NetBrain.Tenants.NetBrainTenant

Represents a tenant the signed-in user can reach (`GET /V1/CMDB/Tenants`).

## NOTES

Supports -WhatIf and -Confirm.

Takes secrets only as a PSCredential or SecureString, and never writes them to output or logs.

## RELATED LINKS

- [Get-NBTenant](Get-NBTenant.md)
- [Move-NBTenant](Move-NBTenant.md)
- [Remove-NBTenant](Remove-NBTenant.md)
- [Set-NBTenant](Set-NBTenant.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
