---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceAccessPolicy.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceAccessPolicy
---

# Get-NBDeviceAccessPolicy

## SYNOPSIS

Gets the device access policies of the current domain, or those a user holds.

## SYNTAX

### Name (Default)

```
Get-NBDeviceAccessPolicy [[-Name] <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### User

```
Get-NBDeviceAccessPolicy -UserName <string> [-AuthenticationServer <string>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

A name without wildcards asks NetBrain for that policy (an error when there is none); a name with wildcards, or none, lists every policy and keeps those that match. With -UserName, the user's policies.

## EXAMPLES

### Example 1: List the domain's device access policies

```powershell
Get-NBDeviceAccessPolicy
```

### Example 2: List the policies a user holds

```powershell
Get-NBDeviceAccessPolicy -UserName alice
```

## PARAMETERS

### -AuthenticationServer

The user's authentication server (NetBrain for a local account); every server when left out.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: User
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

The policy name; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
Aliases:
- PolicyName
ParameterSets:
- Name: Name
  Position: 0
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -UserName

A user, whose policies are listed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: User
  Position: Named
  IsRequired: true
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

-Name takes it from the pipeline by property name (Name, PolicyName). -UserName takes it from the pipeline by property name (UserName). -AuthenticationServer takes it from the pipeline by property name (AuthenticationServer).

## OUTPUTS

### Community.NetBrain.Users.NetBrainDeviceAccessPolicy

Represents a device access policy of the current domain (`GET /V1/CMDB/DeviceAccessPolicy`).

## NOTES

## RELATED LINKS

- [New-NBDeviceAccessPolicy](New-NBDeviceAccessPolicy.md)
- [Remove-NBDeviceAccessPolicy](Remove-NBDeviceAccessPolicy.md)
- [Set-NBDeviceAccessPolicy](Set-NBDeviceAccessPolicy.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
