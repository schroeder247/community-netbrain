---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Install-NBDownloadLibrary.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Install-NBDownloadLibrary
---

# Install-NBDownloadLibrary

## SYNOPSIS

Installs a NetBrain Download library into the domain, or some of its tasks, with each task's default install variables (R13.0.1 and later).

## SYNTAX

### __AllParameterSets

```
Install-NBDownloadLibrary [-LibraryId] <string> [-TaskId <string[]>] [-Wait]
 [-PollInterval <timespan>] [-Timeout <timespan>] [-Connection <NetBrainConnection>] [-WhatIf]
 [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-TaskId installs only those tasks (Get-NBDownloadLibraryTask lists them); every task not deleted when left out. Their prerequisites must be among them or already installed. One library installs at a time. Writes the ids of the tasks being installed; with -Wait, waits until the library is idle and writes its tasks, whose Status tells how the install went.

## EXAMPLES

### Example 1: Install a library and wait for its tasks

```powershell
Get-NBDownloadLibrary 'Golden Config Baseline' | Install-NBDownloadLibrary -Wait
```

### Example 2: Install some of a library's tasks

```powershell
$library = Get-NBDownloadLibrary 'Golden Config Baseline'
$tasks = Get-NBDownloadLibraryTask $library.Id | Where-Object Folder -eq 'IOS'
Install-NBDownloadLibrary $library.Id -TaskId $tasks.Id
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

### -LibraryId

The library's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Id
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

### -PollInterval

How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 10 seconds when left out.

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

### -TaskId

Only these tasks.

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

### -Timeout

How long to wait in all, such as 30m; a bare number is seconds. 2 hours when left out.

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

### -Wait

Waits for it to end.

```yaml
Type: System.Management.Automation.SwitchParameter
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

### System.String

-LibraryId takes it from the pipeline by property name (LibraryId, Id).

## OUTPUTS

### System.String

### Community.NetBrain.DownloadLibraries.NetBrainDownloadTask

Represents a task of a NetBrain Download library: its install state and prerequisites.

## NOTES

Supports -WhatIf and -Confirm.

Returns once NetBrain has accepted the work. -Wait follows it to the end, checking every -PollInterval for at most -Timeout.

On a release older than the one its synopsis names, it stops with a NetBrainVersion error before sending anything.

## RELATED LINKS

- [Get-NBDownloadLibrary](Get-NBDownloadLibrary.md)
- [Uninstall-NBDownloadLibrary](Uninstall-NBDownloadLibrary.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
