---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceModule.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceModule
---

# Get-NBDeviceModule

## SYNOPSIS

Gets a device's modules with their attributes.

## SYNTAX

### Attributes (Default)

```
Get-NBDeviceModule [-Hostname] <string> [[-Name] <string>] [-Attribute <string>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### Names

```
Get-NBDeviceModule [-Hostname] <string> -NameOnly [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Every module unless -Name names one (NetBrain answers a module's attributes one module per call); -Attribute reads one attribute; -NameOnly writes the module names alone.

## EXAMPLES

### Example 1: List a device's modules

```powershell
Get-NBDeviceModule core1
```

### Example 2: List module names only

```powershell
Get-NBDeviceModule core1 -NameOnly
```

## PARAMETERS

### -Attribute

One attribute, such as sn or a customized attribute.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- AttributeName
ParameterSets:
- Name: Attributes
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

One module, by its full name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- ModuleName
ParameterSets:
- Name: Attributes
  Position: 1
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -NameOnly

Writes the module names alone.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Names
  Position: Named
  IsRequired: true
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

### Community.NetBrain.Modules.NetBrainDeviceModule

Represents a module of a device, such as a line card, with its attributes (`GET /V1/CMDB/Modules/Attributes`).

### System.String

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
