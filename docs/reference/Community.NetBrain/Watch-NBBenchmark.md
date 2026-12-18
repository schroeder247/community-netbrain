---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Watch-NBBenchmark.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Watch-NBBenchmark
---

# Watch-NBBenchmark

## SYNOPSIS

Follows a benchmark task's runs live: writes each run when it starts and again when its state changes, scheduled runs included.

## SYNTAX

### __AllParameterSets

```
Watch-NBBenchmark [-Name] <string> [-Since <datetime>] [-PollIntervalSec <int>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Runs until Ctrl+C. Only runs that start or change after it starts are written, unless -Since asks for the runs started since then first. Pipe a finished run to Get-NBBenchmarkResult. It polls every 30 seconds by default.

## EXAMPLES

### Example 1: Follow a scheduled benchmark's runs

```powershell
Watch-NBBenchmark Daily | Format-Table RunId, Status, StartTime, EndTime
```

### Example 2: List the devices each run failed to reach, as soon as it ends

```powershell
Watch-NBBenchmark Daily | Where-Object IsFinished | Get-NBBenchmarkResult -Task Daily -Filter RetrievalFailed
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

### -Since

Writes the runs started since this time first. Times without a zone are local.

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

### System.String

-Name takes it from the pipeline by property name (Name, Task, TaskName).

## OUTPUTS

### Community.NetBrain.Benchmark.NetBrainBenchmarkRun

Represents one run of a benchmark task (`GET /V1/CMDB/Benchmark/Tasks/{taskname}/Runs`).

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
