---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Export-NBChangeAnalysisReport.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Export-NBChangeAnalysisReport
---

# Export-NBChangeAnalysisReport

## SYNOPSIS

Exports a Change Analysis report of what changed on devices between two times, and saves it (8.03 and later).

## SYNTAX

### __AllParameterSets

```
Export-NBChangeAnalysisReport [-Start] <datetime> [-End] <datetime> -DataType <string[]>
 -Path <string> [-DeviceId <string[]>] [-PollInterval <timespan>] [-Timeout <timespan>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-DataType takes NetBrain's data type codes, such as config/config, sysTable/routeTable or nctTable/BGP Neighbors. Every device in the domain unless -DeviceId narrows them. Waits until NetBrain has processed every file, then writes the report to -Path (a file, overwritten, or an existing folder, where it gets NetBrain's name) and its FileInfo. Times without a zone are local.

## EXAMPLES

### Example 1: Export what changed in configurations yesterday

Asks NetBrain for a report of configuration changes over the last day and saves it in the current folder.

```powershell
Export-NBChangeAnalysisReport -Start (Get-Date).AddDays(-1) -End (Get-Date) -DataType config/config -Path .
```

## PARAMETERS

### -Confirm

Asks for confirmation before each change.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases:
- cf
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

### -DataType

The data type codes, such as config/config.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -DeviceId

The devices' ids; every device when left out.

```yaml
Type: System.String[]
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

### -End

The report's end.

```yaml
Type: System.DateTime
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 1
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Path

The file to write, or a folder to write it in.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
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

How long to pause between progress checks, such as 30s; a bare number is seconds. 3 seconds when left out.

```yaml
Type: System.TimeSpan
DefaultValue: ''
SupportsWildcards: false
Aliases:
- PollIntervalSec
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

The report's start.

```yaml
Type: System.DateTime
DefaultValue: ''
SupportsWildcards: false
Aliases: []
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

### -Timeout

How long to wait in all, such as 30m; a bare number is seconds. 30 minutes when left out.

```yaml
Type: System.TimeSpan
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TimeoutSec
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

### -WhatIf

Shows what the command would change, without changing it.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases:
- wi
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

### System.IO.FileInfo

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
