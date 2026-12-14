---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBNetworkDefinition.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBNetworkDefinition
---

# Get-NBNetworkDefinition

## SYNOPSIS

Gets the Network Definitions: the device type and driver NetBrain gives the devices in each address range (R12.3 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBNetworkDefinition [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Writes every definition with its address range, device type and driver, reading NetBrain's pages to the end.

## EXAMPLES

### Example 1: List the Network Definitions

```powershell
Get-NBNetworkDefinition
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### Community.NetBrain.NetworkDefinitions.NetBrainNetworkDefinition

Represents a Network Definition: the device type and driver NetBrain gives the devices in an address range.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [New-NBNetworkDefinition](New-NBNetworkDefinition.md)
- [Remove-NBNetworkDefinition](Remove-NBNetworkDefinition.md)
- [Set-NBNetworkDefinition](Set-NBNetworkDefinition.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
