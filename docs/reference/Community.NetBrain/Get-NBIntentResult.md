---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBIntentResult.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBIntentResult
---

# Get-NBIntentResult

## SYNOPSIS

Gets a Network Intent's results: its status codes, CSV tables, the commands' raw data and its maps (R12 and later).

## SYNTAX

### Task (Default)

```
Get-NBIntentResult [-Endpoint] <string> [-ResultId] <string> [-Output <NetBrainIntentOutput[]>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### Latest

```
Get-NBIntentResult -Intent <string> [-Start <datetime>] [-End <datetime>]
 [-Output <NetBrainIntentOutput[]>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

With -Endpoint and -ResultId, a result of a TAF Lite task (pipe the Intents of Get-NBTafLiteTask); with -Intent, the intent's latest results, whatever ran it, from -Start to -End. -Output narrows the parts. A result may carry only a DownloadTicketId: pipe it to Save-NBDownload.

## EXAMPLES

### Example 1: Read a Network Intent's latest results

```powershell
Get-NBIntentResult -Intent 'Core BGP health' -Output StatusCodes, Csv
```

### Example 2: Read the results of a TAF Lite run

Follows the run to its end, then reads each intent's results by the ids it wrote.

```powershell
$key = Read-Host 'Pass key' -AsSecureString
$status = Start-NBTafLiteTask core-health -PassKey $key -Wait
$status.Intents | ForEach-Object { Get-NBIntentResult core-health $_.ResultId -Output All }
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

The latest run time.

```yaml
Type: System.Nullable`1[System.DateTime]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Latest
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Endpoint

The ADT view's endpoint.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Task
  Position: 0
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Intent

The Network Intent's id or path, such as Public\ni1.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Latest
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Output

The parts: All (the default), RawData, StatusCodes, Csv, Maps.

```yaml
Type: Community.NetBrain.TafLite.NetBrainIntentOutput[]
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

### -ResultId

The intent result's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Task
  Position: 1
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Start

The earliest run time.

```yaml
Type: System.Nullable`1[System.DateTime]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Latest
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

-ResultId takes it from the pipeline by property name (ResultId).

## OUTPUTS

### Community.NetBrain.TafLite.NetBrainIntentResult

Represents a Network Intent's results: its status codes, CSV tables, the commands' raw data and its maps.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
