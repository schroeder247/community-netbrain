---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBNetworkSetting.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBNetworkSetting
---

# Get-NBNetworkSetting

## SYNOPSIS

Gets network settings, with how many devices use each (R11.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBNetworkSetting [[-Kind] <NetBrainNetworkSettingKind>] [[-Alias] <string>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

From R12.3 every kind is listed, front servers included; R11.1 to R12.1 list the Telnet/SSH logins alone. -Kind and -Alias (wildcards allowed) filter. Secret fields are never printed.

## EXAMPLES

### Example 1: List the Telnet/SSH logins and how many devices use each

```powershell
Get-NBNetworkSetting TelnetLogin
```

### Example 2: Find logins no device uses

```powershell
Get-NBNetworkSetting TelnetLogin | Where-Object DeviceCount -eq 0
```

## PARAMETERS

### -Alias

Only settings of this alias; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
Aliases: []
ParameterSets:
- Name: (All)
  Position: 1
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

### -Kind

Only settings of this kind.

```yaml
Type: System.Nullable`1[Community.NetBrain.NetworkSettings.NetBrainNetworkSettingKind]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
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

### Community.NetBrain.NetworkSettings.NetBrainNetworkSetting

Represents a network setting as NetBrain lists it, its common fields named and the rest of its kind's fields in AdditionalProperties as NetBrain sent them. NetBrain answers secret fields empty in its examples; whatever it sends is kept there, and never printed.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [New-NBNetworkSetting](New-NBNetworkSetting.md)
- [Remove-NBNetworkSetting](Remove-NBNetworkSetting.md)
- [Set-NBNetworkSetting](Set-NBNetworkSetting.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
