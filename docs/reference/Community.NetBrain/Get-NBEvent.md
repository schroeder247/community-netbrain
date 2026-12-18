---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBEvent.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBEvent
---

# Get-NBEvent

## SYNOPSIS

Gets Event Console's events: the alerts Qapps, monitors, benchmarks and triggered diagnoses raise (8.0 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBEvent [-Scope <NetBrainEventScope[]>] [-Level <NetBrainEventLevel[]>] [-Start <datetime>]
 [-End <datetime>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Every scope (Mine, Shared, Global) and level (Information, Warning, Error) at any time unless narrowed. Times without a zone are local. Pipe the events to Set-NBEvent or Remove-NBEvent.

## EXAMPLES

### Example 1: List today's errors

```powershell
Get-NBEvent -Level Error -Start (Get-Date).Date
```

### Example 2: List your own and shared warnings

```powershell
Get-NBEvent -Scope Mine, Shared -Level Warning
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

### -End

The latest time of the events.

```yaml
Type: System.Nullable`1[System.DateTime]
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

### -Level

Which levels: Information, Warning, Error; all three when left out.

```yaml
Type: Community.NetBrain.Events.NetBrainEventLevel[]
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

### -Scope

Whose events: Mine, Shared, Global; all three when left out.

```yaml
Type: Community.NetBrain.Events.NetBrainEventScope[]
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

### -Start

The earliest time of the events.

```yaml
Type: System.Nullable`1[System.DateTime]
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

## OUTPUTS

### Community.NetBrain.Events.NetBrainEvent

Represents an Event Console event.

## NOTES

## RELATED LINKS

- [Remove-NBEvent](Remove-NBEvent.md)
- [Set-NBEvent](Set-NBEvent.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
- [Watch-NBEvent](Watch-NBEvent.md)
