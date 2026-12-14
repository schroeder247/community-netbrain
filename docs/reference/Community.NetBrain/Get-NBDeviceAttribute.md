---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceAttribute.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceAttribute
---

# Get-NBDeviceAttribute

## SYNOPSIS

Gets a device's attributes as one object, one property per attribute.

## SYNTAX

### __AllParameterSets

```
Get-NBDeviceAttribute [-Hostname] <string> [[-Name] <string>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Name gets a single attribute.

## EXAMPLES

### Example 1: Read a device's attributes

Writes one object with a property per attribute.

```powershell
Get-NBDeviceAttribute core1
```

### Example 2: Read one attribute of many devices

```powershell
Get-NBDevice -Filter @{ site = 'My Network/US/HQ' } | Get-NBDeviceAttribute -Name serialNumber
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

### -Hostname

The device.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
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

### -Name

One attribute, such as vendor or a customized attribute.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- AttributeName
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Hostname takes it from the pipeline by property name (Hostname).

## OUTPUTS

### System.Management.Automation.PSObject

## NOTES

## RELATED LINKS

- [Set-NBDeviceAttribute](Set-NBDeviceAttribute.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
