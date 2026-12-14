---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBFrontServer.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBFrontServer
---

# Get-NBFrontServer

## SYNOPSIS

Gets the Front Servers, whether each is registered and connected, and its tenant (R12.3 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBFrontServer [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

NetBrain starts a Worker Server to check the connections, so this may take a while.

## EXAMPLES

### Example 1: List front servers that are not connected

```powershell
Get-NBFrontServer | Where-Object { -not $_.Connected }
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

### Community.NetBrain.DataCenter.NetBrainFrontServer

Represents a Front Server: whether it is registered and connected, and its tenant.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
