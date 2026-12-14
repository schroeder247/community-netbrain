---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBRole.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBRole
---

# Get-NBRole

## SYNOPSIS

Gets roles and the privileges they grant.

## SYNTAX

### __AllParameterSets

```
Get-NBRole [[-Name] <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

A name without wildcards asks NetBrain for that role (an error when there is none); a name with wildcards, or none, lists every role and keeps those that match.

## EXAMPLES

### Example 1: List roles

```powershell
Get-NBRole
```

### Example 2: See what a role grants

```powershell
(Get-NBRole Engineer).Privileges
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

The role's name; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
Aliases:
- RoleName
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

-Name takes it from the pipeline by property name (Name, RoleName).

## OUTPUTS

### Community.NetBrain.Users.NetBrainRole

Represents a role (`GET /V1/CMDB/Roles`).

## NOTES

## RELATED LINKS

- [New-NBRole](New-NBRole.md)
- [Remove-NBRole](Remove-NBRole.md)
- [Set-NBRole](Set-NBRole.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
