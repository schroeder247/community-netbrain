---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBTriggeredEvent.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBTriggeredEvent
---

# Get-NBTriggeredEvent

## SYNOPSIS

Gets how NetBrain handled an event a third-party system sent it: whether it matched an event template, and the state of the task it started (8.02 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBTriggeredEvent [-EventId] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the event by the id New-NBTriggeredEvent wrote, or takes it through the pipeline.

## EXAMPLES

### Example 1: See how NetBrain handled an event

```powershell
New-NBTriggeredEvent @{ number = 'INC0012345'; cmdb_ci = 'core1'; short_description = 'BGP down' } | Get-NBTriggeredEvent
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

### -EventId

The event's id.

```yaml
Type: System.String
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-EventId takes it from the pipeline by value or by property name (EventId).

## OUTPUTS

### Community.NetBrain.Events.NetBrainTriggeredEvent

Represents how NetBrain handled an event a third-party system sent it (Event Driven Trigger, 8.02 and later).

## NOTES

## RELATED LINKS

- [New-NBTriggeredEvent](New-NBTriggeredEvent.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
