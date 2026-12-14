---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBUser.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBUser
---

# Get-NBUser

## SYNOPSIS

Gets NetBrain user accounts.

## SYNTAX

### __AllParameterSets

```
Get-NBUser [[-Name] <string>] [-AuthenticationServer <string>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

A name without wildcards asks NetBrain for that account (an error when there is none); a name with wildcards, or none, lists every account and keeps those that match.

## EXAMPLES

### Example 1: List user accounts

```powershell
Get-NBUser
```

### Example 2: Get an external user

```powershell
Get-NBUser jdoe -AuthenticationServer CorpAD
```

## PARAMETERS

### -AuthenticationServer

The account's authentication server (NetBrain for a local account), when two servers have the name.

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

The user name; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
Aliases:
- UserName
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

-Name takes it from the pipeline by property name (Name, UserName). -AuthenticationServer takes it from the pipeline by property name (AuthenticationServer).

## OUTPUTS

### Community.NetBrain.Users.NetBrainUser

Represents a NetBrain user account (`GET /V1/CMDB/Users`). 8.x servers send fewer fields: what they leave out is $null (or Unknown).

## NOTES

## RELATED LINKS

- [New-NBUser](New-NBUser.md)
- [Remove-NBUser](Remove-NBUser.md)
- [Set-NBUser](Set-NBUser.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
