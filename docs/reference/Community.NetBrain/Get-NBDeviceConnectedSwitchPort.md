---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceConnectedSwitchPort.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceConnectedSwitchPort
---

# Get-NBDeviceConnectedSwitchPort

## SYNOPSIS

Gets the switch port an end system is connected to.

## SYNTAX

### __AllParameterSets

```
Get-NBDeviceConnectedSwitchPort [-Ip] <ipaddress> [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

- Get-NBConnectedSwitchPort

## DESCRIPTION

Pipe devices from Get-NBDevice: their management address binds to -Ip.

## EXAMPLES

### Example 1: Find the switch port an end system is on

```powershell
Get-NBDeviceConnectedSwitchPort 10.20.30.40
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

### -Ip

The end system's IP address.

```yaml
Type: System.Net.IPAddress
DefaultValue: ''
SupportsWildcards: false
Aliases:
- MgmtIp
- ManagementIp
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

Taken from the pipeline by the parameters marked so in PARAMETERS.

### System.Net.IPAddress

-Ip takes it from the pipeline by property name (Ip, MgmtIp, ManagementIp).

## OUTPUTS

### Community.NetBrain.Topology.NetBrainConnectedSwitchPort

Represents the switch port an end system connects to.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
