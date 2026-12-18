---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Watch-NBEvent.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Watch-NBEvent
---

# Watch-NBEvent

## SYNOPSIS

Follows Event Console live: writes each event as it appears, and again when its count, acknowledgement or state changes (8.0 and later).

## SYNTAX

### __AllParameterSets

```
Watch-NBEvent [-Scope <NetBrainEventScope[]>] [-Level <NetBrainEventLevel[]>] [-Since <datetime>]
 [-PollIntervalSec <int>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Runs until Ctrl+C, or until a command downstream such as Select-Object -First has enough. Only what happens after it starts is written, unless -Since asks for what is already there first. Each event carries its Level. NetBrain has no push channel, so this polls, every 30 seconds by default.

## EXAMPLES

### Example 1: Follow errors and warnings as they happen

```powershell
Watch-NBEvent -Level Error, Warning | Format-Table LastTime, Level, Device, Description
```

Writes each new or changed event until Ctrl+C.

### Example 2: Start with the last hour, then keep following

```powershell
Watch-NBEvent -Since (Get-Date).AddHours(-1) -PollIntervalSec 15
```

### Example 3: Stop after the first error

```powershell
$first = Watch-NBEvent -Level Error | Select-Object -First 1
Set-NBEvent $first.EventId -Acknowledge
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

### -PollIntervalSec

Seconds between polls.

```yaml
Type: System.Int32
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

### -Since

Writes the events since this time first. Times without a zone are local.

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

- [Get-NBEvent](Get-NBEvent.md)
- [Remove-NBEvent](Remove-NBEvent.md)
- [Set-NBEvent](Set-NBEvent.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
