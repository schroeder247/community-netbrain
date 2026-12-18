---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBNetworkSettingUsage.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBNetworkSettingUsage
---

# Get-NBNetworkSettingUsage

## SYNOPSIS

Gets how many devices use a Telnet/SSH login, and which (R11.1a and later).

## SYNTAX

### __AllParameterSets

```
Get-NBNetworkSettingUsage [-Alias] <string> [-Refresh] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the login by alias, or takes logins from Get-NBNetworkSetting through the pipeline. -Refresh has NetBrain recount every login's devices first, since the count is kept, not computed on each call.

## EXAMPLES

### Example 1: Recount, then see which devices use a login

```powershell
Get-NBNetworkSettingUsage ops-ssh -Refresh | Select-Object -ExpandProperty Devices
```

### Example 2: Find Telnet/SSH logins no device uses

```powershell
Get-NBNetworkSetting -Kind TelnetLogin | Get-NBNetworkSettingUsage -Refresh | Where-Object DeviceCount -eq 0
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

### -Refresh

Has NetBrain recount the devices of every login first, once for the whole pipeline.

```yaml
Type: System.Management.Automation.SwitchParameter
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Alias takes it from the pipeline by property name (Alias, Name).

## OUTPUTS

### Community.NetBrain.NetworkSettings.NetBrainTelnetLoginUsage

Represents how many devices use a Telnet/SSH login, and which.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
