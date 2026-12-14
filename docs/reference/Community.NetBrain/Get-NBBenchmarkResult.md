---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBBenchmarkResult.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBBenchmarkResult
---

# Get-NBBenchmarkResult

## SYNOPSIS

Gets how a benchmark run went, device by device (R10.1 and later).

## SYNTAX

### Details (Default)

```
Get-NBBenchmarkResult [-Task] <string> [-RunId <string>] [-Filter <NetBrainBenchmarkResultFilter>]
 [-IncludeDeviceGroup <string>] [-ExcludeDeviceGroup <string>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

### Names

```
Get-NBBenchmarkResult [-Task] <string> -NameOnly [-RunId <string>]
 [-Filter <NetBrainBenchmarkResultFilter>] [-IncludeDeviceGroup <string>]
 [-ExcludeDeviceGroup <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

The task's last run unless -RunId names one (pipe a run from Start-NBBenchmarkTask -Wait or Get-NBBenchmarkTaskRun). -Filter selects the devices; -NameOnly writes their hostnames alone.

## EXAMPLES

### Example 1: See which devices failed a benchmark's last run

```powershell
Get-NBBenchmarkResult 'Daily benchmark' -Filter RetrievalFailed
```

### Example 2: List only the names

```powershell
Get-NBBenchmarkResult 'Daily benchmark' -Filter ConfigurationRetrievalFailed -NameOnly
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

### -ExcludeDeviceGroup

Not the devices of this group (its full path).

```yaml
Type: System.String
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

### -Filter

Which devices.

```yaml
Type: Community.NetBrain.Benchmark.NetBrainBenchmarkResultFilter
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

### -IncludeDeviceGroup

Only the devices of this group (its full path).

```yaml
Type: System.String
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

### -NameOnly

Writes the devices' hostnames alone.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Names
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -RunId

The run; the task's last when left out.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Task

The task name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TaskName
- Name
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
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

-RunId takes it from the pipeline by property name (RunId).

## OUTPUTS

### Community.NetBrain.Benchmark.NetBrainBenchmarkDeviceResult

Represents how a benchmark run went for one device (`POST /V1/CMDB/Benchmark/Result/DeviceInfo`, R10.0a and later). Each outcome is as NetBrain writes it, such as `Succeed`, `Failed` or `N/A`.

### System.String

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
