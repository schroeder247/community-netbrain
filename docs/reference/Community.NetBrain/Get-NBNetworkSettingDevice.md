---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBNetworkSettingDevice.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBNetworkSettingDevice
---

# Get-NBNetworkSettingDevice

## SYNOPSIS

Gets the devices that use a Telnet/SSH login, by hostname (R11.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBNetworkSettingDevice [-Alias] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the login by alias, or takes logins from Get-NBNetworkSetting through the pipeline. Pages are read as the pipeline asks for them.

## EXAMPLES

### Example 1: List the devices that use a login

```powershell
Get-NBNetworkSettingDevice 'netops-ssh'
```

### Example 2: List the devices of every login

Pipes each login; its Alias binds.

```powershell
Get-NBNetworkSetting TelnetLogin | Get-NBNetworkSettingDevice
```

## PARAMETERS

### -Alias

The Telnet/SSH login's alias.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Name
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

### System.String

-Alias takes it from the pipeline by property name (Alias, Name).

## OUTPUTS

### System.String

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
