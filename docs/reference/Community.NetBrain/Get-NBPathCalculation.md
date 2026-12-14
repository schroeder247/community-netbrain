---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBPathCalculation.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBPathCalculation
---

# Get-NBPathCalculation

## SYNOPSIS

Gets what a path calculation found, its hops, or its state.

## SYNTAX

### Overview (Default)

```
Get-NBPathCalculation [-TaskId] <string> [-Wait] [-PollInterval <timespan>] [-Timeout <timespan>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### Hop

```
Get-NBPathCalculation [-TaskId] <string> -Hop [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

### Status

```
Get-NBPathCalculation [-TaskId] <string> -Status [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Writes the calculation's overview (paths, branches and hops, with why a branch failed); -Hop writes its hops instead, -Status its state (R10.1 and later). -Wait (R10.1 and later) waits for the calculation to finish first. Pipe the task id from Start-NBPathCalculation.

## EXAMPLES

### Example 1: Wait for a path and read its hops

```powershell
$task = Start-NBPathCalculation 10.1.1.10 10.2.2.20
Get-NBPathCalculation $task -Wait
Get-NBPathCalculation $task -Hop
```

### Example 2: Check a calculation's state

```powershell
Get-NBPathCalculation $task -Status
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

### -Hop

Writes the calculation's hops (NetBrain's Result) rather than its overview.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Hop
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -PollInterval

How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 2 seconds when left out.

```yaml
Type: System.TimeSpan
DefaultValue: ''
SupportsWildcards: false
Aliases:
- PollIntervalSec
ParameterSets:
- Name: Overview
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Status

Writes the calculation's state (R10.1 and later).

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Status
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -TaskId

The calculation's task id.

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

### -Timeout

How long to wait in all, such as 30m; a bare number is seconds. 10 minutes when left out.

```yaml
Type: System.TimeSpan
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TimeoutSec
ParameterSets:
- Name: Overview
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Wait

Waits for the calculation to finish before writing its overview (R10.1 and later).

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Overview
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

-TaskId takes it from the pipeline by value or by property name (TaskId).

## OUTPUTS

### Community.NetBrain.Paths.NetBrainPathOverview

Represents what a path calculation found (one entry of `path_overview`, GET /V1/CMDB/Path/Calculation/{taskID}/OverView): the paths from the source to the destination, each a set of branches of hops.

### Community.NetBrain.Paths.NetBrainPathHop

Represents one hop of a calculated path (`GET /V1/CMDB/Path/Calculation/{taskID}/Result`); the hops link into a directed graph through NextHopIds.

### Community.NetBrain.Paths.NetBrainPathCalculationStatus

Represents a path calculation's state (`result.resultCode`, R10 and later).

## NOTES

Returns once NetBrain has accepted the work. -Wait follows it to the end, checking every -PollIntervalSec seconds for at most -TimeoutSec seconds.

On a release older than the one its synopsis names, it stops with a NetBrainVersion error before sending anything.

## RELATED LINKS

- [Start-NBPathCalculation](Start-NBPathCalculation.md)
- [Stop-NBPathCalculation](Stop-NBPathCalculation.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
