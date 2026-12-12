---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Add-NBDomainUser.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Add-NBDomainUser
---

# Add-NBDomainUser

## SYNOPSIS

Gives users access to a domain, with their roles there.

## SYNTAX

### __AllParameterSets

```
Add-NBDomainUser [-UserName] <string[]> [-Role <NetBrainDomainRole[]>] [-Domain <string>]
 [-Tenant <string>] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the users, or takes them from Get-NBUser through the pipeline. -Role takes DomainAdmin, DomainUser, PowerUser, Engineer, Guest, NetworkChangeCreator and NetworkChangeExecutor. The working domain (Set-NBDomain) unless -Domain names one.

## EXAMPLES

### Example 1: Give users a role in a domain

Gives two users the Engineer role in the Lab domain.

```powershell
Add-NBDomainUser alice, bob -Domain Lab -Role Engineer
```

### Example 2: Give a tenant's users access to a domain

Pipes user names from a file; -Tenant tells two domains of the same name apart.

```powershell
Get-Content ./engineers.txt | Add-NBDomainUser -Domain Production -Tenant 'Initial Tenant' -Role Engineer, NetworkChangeCreator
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

### -Domain

The domain, by name or id; the working domain when left out.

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

### -Role

The roles the users hold in the domain.

```yaml
Type: Community.NetBrain.Tenants.NetBrainDomainRole[]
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

### -Tenant

The domain's tenant, by name or id, when a domain name is in more than one.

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

### -UserName

The users, by name.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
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

### System.String[]

-UserName takes it from the pipeline by value or by property name (UserName).

## OUTPUTS

### System.Void

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Remove-NBDomainUser](Remove-NBDomainUser.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
