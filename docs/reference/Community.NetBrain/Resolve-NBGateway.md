---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Resolve-NBGateway.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Resolve-NBGateway
---

# Resolve-NBGateway

## SYNOPSIS

Gets the gateways NetBrain resolves for a path's source.

## SYNTAX

### __AllParameterSets

```
Resolve-NBGateway [-Source] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Pipe one gateway, unchanged, to Start-NBPathCalculation. To choose the gateway of a client NetBrain cannot resolve, resolve an unused address in the gateway's subnet and pass the client's own address as -Source to Start-NBPathCalculation; resolving the gateway device's own address makes the path start at the gateway.

## EXAMPLES

### Example 1: See the gateways for a path's source

```powershell
Resolve-NBGateway 10.1.1.10
```

### Example 2: Calculate a path through a chosen gateway

Pipes the first gateway to Start-NBPathCalculation.

```powershell
Resolve-NBGateway 10.1.1.10 | Select-Object -First 1 | Start-NBPathCalculation 10.1.1.10 10.2.2.20 -Wait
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

### -Source

The source's IP address or hostname.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- IpOrHost
- Hostname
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Source takes it from the pipeline by value or by property name (Source, IpOrHost, Hostname).

## OUTPUTS

### Community.NetBrain.Paths.NetBrainPathGateway

Represents a gateway NetBrain resolved for a path's source (`GET /V1/CMDB/Path/Gateways`): the value a path calculation takes as its source gateway, sent back exactly as the server answered it, unknown fields included.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
