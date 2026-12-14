---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBBenchmarkTaskStatus.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBBenchmarkTaskStatus
---

# Get-NBBenchmarkTaskStatus

## SYNOPSIS

Gets a benchmark task's state.

## SYNTAX

### __AllParameterSets

```
Get-NBBenchmarkTaskStatus [-Name] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

NetBrain has no call that lists benchmark tasks or reads their definition; name the task.

## EXAMPLES

### Example 1: Check whether a benchmark is running

```powershell
Get-NBBenchmarkTaskStatus 'Daily benchmark'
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

### -Name

The task name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Task
- TaskName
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

-Name takes it from the pipeline by property name (Name, Task, TaskName).

## OUTPUTS

### Community.NetBrain.Benchmark.NetBrainBenchmarkTaskStatus

Represents a benchmark task's or run's state (`taskStatus`, `status`).

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
