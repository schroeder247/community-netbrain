---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBPluginSchedule.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBPluginSchedule
---

# Get-NBPluginSchedule

## SYNOPSIS

Gets a scheduled plugin task: the plugins it runs, when, and its last run's id (R13).

## SYNTAX

### __AllParameterSets

```
Get-NBPluginSchedule [-Id] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Takes a task's id from the pipeline (pipe Set-NBPluginSchedule's output). Writes the task as NetBrain stores it: its schedule, plugins and enabled state, and LastExecId for Get-NBPluginRun and Get-NBPluginLog.

## EXAMPLES

### Example 1: Get a scheduled plugin task

```powershell
Get-NBPluginSchedule 6f1d2c3b-4a5e-4f60-8b7c-9d0e1f2a3b4c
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

### -Id

The task's id.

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

-Id takes it from the pipeline by value or by property name (Id).

## OUTPUTS

### Community.NetBrain.Plugins.NetBrainSchedulePluginTask

Represents a scheduled plugin task: the plugins it runs, and when.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [Set-NBPluginSchedule](Set-NBPluginSchedule.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
