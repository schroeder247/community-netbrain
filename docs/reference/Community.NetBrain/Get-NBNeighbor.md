---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBNeighbor.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBNeighbor
---

# Get-NBNeighbor

## SYNOPSIS

Gets devices' neighbor connections by topology.

## SYNTAX

### __AllParameterSets

```
Get-NBNeighbor [-Hostname] <string[]> [-TopologyType <NetBrainTopologyType[]>] [-ExcludeSharedLink]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Layer 3 and layer 2 when -TopologyType is left out. NetBrain documents this call from 8.01; -ExcludeSharedLink needs R12 or later.

## EXAMPLES

### Example 1: List a device's layer 3 neighbors

```powershell
Get-NBNeighbor core1 -TopologyType Layer3
```

### Example 2: List the neighbors of a site's devices

Sends every piped device in one call.

```powershell
Get-NBSiteDevice 'My Network/US/HQ' | Get-NBNeighbor
```

### Example 3: Leave out neighbors on a shared link (R12 and later)

```powershell
Get-NBNeighbor core1 -TopologyType Layer2 -ExcludeSharedLink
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

### -ExcludeSharedLink

Leaves out the neighbors on the same link in the same medium (R12 and later).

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

### -Hostname

The devices.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -TopologyType

The topologies.

```yaml
Type: Community.NetBrain.Topology.NetBrainTopologyType[]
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

### System.String[]

-Hostname takes it from the pipeline by value or by property name (Hostname).

## OUTPUTS

### Community.NetBrain.Topology.NetBrainNeighbor

Represents one neighbor connection of a device.

## NOTES

With -ExcludeSharedLink on a release older than R12, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
