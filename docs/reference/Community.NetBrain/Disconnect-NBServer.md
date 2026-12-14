---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Disconnect-NBServer.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Disconnect-NBServer
---

# Disconnect-NBServer

## SYNOPSIS

Signs out of a NetBrain server and forgets the connection.

## SYNTAX

### __AllParameterSets

```
Disconnect-NBServer [[-Connection] <NetBrainConnection>] [-All] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Ends the server session now rather than at the server's idle timeout. With -All, every connection of this session.

## EXAMPLES

### Example 1: Sign out of the current server

Ends the NetBrain session and forgets the connection.

```powershell
Disconnect-NBServer
```

### Example 2: Sign out of every server

Ends every connection of this PowerShell session.

```powershell
Disconnect-NBServer -All
```

## PARAMETERS

### -All

Disconnects every connection of this session.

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

### -Connection

The connection, or its name; the current one when left out.

```yaml
Type: Community.NetBrain.PowerShell.NetBrainConnection
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Session
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: false
  ValueFromPipeline: true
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

### Community.NetBrain.PowerShell.NetBrainConnection

-Connection takes it from the pipeline by value.

## OUTPUTS

### System.Void

## NOTES

## RELATED LINKS

- [Connect-NBServer](Connect-NBServer.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
