---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/New-NBDeviceAttributeDefinition.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: New-NBDeviceAttributeDefinition
---

# New-NBDeviceAttributeDefinition

## SYNOPSIS

Adds a customized attribute to NetBrain's device schema: of devices, of one kind of interface, or of modules.

## SYNTAX

### Device (Default)

```
New-NBDeviceAttributeDefinition [-Name] <string> [-DataType] <NetBrainAttributeDataType>
 [-DisplayName <string>] [-DeviceType <string[]>] [-ItemDataType <NetBrainAttributeDataType>]
 [-Column <NetBrainAttributeColumn[]>] [-FullSearch] [-Connection <NetBrainConnection>] [-WhatIf]
 [-Confirm] [<CommonParameters>]
```

### Interface

```
New-NBDeviceAttributeDefinition [-Name] <string> [-DataType] <NetBrainAttributeDataType>
 -InterfaceType <NetBrainInterfaceType> [-DisplayName <string>] [-DeviceType <string[]>]
 [-ItemDataType <NetBrainAttributeDataType>] [-Column <NetBrainAttributeColumn[]>] [-FullSearch]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### Module

```
New-NBDeviceAttributeDefinition [-Name] <string> [-DataType] <NetBrainAttributeDataType> -Module
 [-DisplayName <string>] [-DeviceType <string[]>] [-ItemDataType <NetBrainAttributeDataType>]
 [-Column <NetBrainAttributeColumn[]>] [-FullSearch] [-Connection <NetBrainConnection>] [-WhatIf]
 [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Of devices unless -InterfaceType or -Module says otherwise. Set values afterwards with Set-NBDeviceAttribute, Set-NBInterfaceAttribute or Set-NBDeviceModuleAttribute.

## EXAMPLES

### Example 1: Add a text attribute to devices

```powershell
New-NBDeviceAttributeDefinition assetTag Text -DisplayName 'Asset tag' -FullSearch
```

### Example 2: Add a table attribute

```powershell
$columns = [Community.NetBrain.Devices.NetBrainAttributeColumn]@{ Name = 'Circuit'; DataType = 'Text' },
    [Community.NetBrain.Devices.NetBrainAttributeColumn]@{ Name = 'Speed'; DataType = 'Number' }
New-NBDeviceAttributeDefinition circuits Table -Column $columns
```

## PARAMETERS

### -Column

The columns of a Table attribute: [Community.NetBrain.Devices.NetBrainAttributeColumn] objects.

```yaml
Type: Community.NetBrain.Devices.NetBrainAttributeColumn[]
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

### -DataType

The data type.

```yaml
Type: Community.NetBrain.Devices.NetBrainAttributeDataType
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 1
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -DeviceType

The device types it applies to, such as 'Cisco Router'; all when left out.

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

### -DisplayName

The name NetBrain's user interface shows.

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

### -FullSearch

Indexes the attribute for NetBrain's full-scope search.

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

### -InterfaceType

Adds it to this kind of interface.

```yaml
Type: Community.NetBrain.Interfaces.NetBrainInterfaceType
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Interface
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -ItemDataType

The data type of each value of a List attribute.

```yaml
Type: System.Nullable`1[Community.NetBrain.Devices.NetBrainAttributeDataType]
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

Adds it to modules.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Module
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Name

The attribute's name (case-sensitive).

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- AttributeName
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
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

## OUTPUTS

### System.Void

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Remove-NBDeviceAttributeDefinition](Remove-NBDeviceAttributeDefinition.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
