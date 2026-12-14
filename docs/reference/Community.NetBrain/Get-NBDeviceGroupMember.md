---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceGroupMember.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceGroupMember
---

# Get-NBDeviceGroupMember

## SYNOPSIS

Gets the hostnames of the devices in a device group.

## SYNTAX

### __AllParameterSets

```
Get-NBDeviceGroupMember [-Group] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Pipe groups from Get-NBDeviceGroup, or name one by id with -Group.

## EXAMPLES

### Example 1: List a group's devices

Pipes the group, whose id binds to -Group.

```powershell
Get-NBDeviceGroup -Name 'Core routers' | Get-NBDeviceGroupMember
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

### -Group

The group's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Id
- GroupId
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Group takes it from the pipeline by property name (Group, Id, GroupId).

## OUTPUTS

### System.String

## NOTES

## RELATED LINKS

- [Add-NBDeviceGroupMember](Add-NBDeviceGroupMember.md)
- [Remove-NBDeviceGroupMember](Remove-NBDeviceGroupMember.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
