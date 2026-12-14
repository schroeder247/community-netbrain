---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Remove-NBBenchmarkTask.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Remove-NBBenchmarkTask
---

# Remove-NBBenchmarkTask

## SYNOPSIS

Deletes a benchmark task.

## SYNTAX

### __AllParameterSets

```
Remove-NBBenchmarkTask [-Name] <string> [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

A run in progress goes on; asks for confirmation unless -Confirm:$false.

## EXAMPLES

### Example 1: Delete a benchmark task

```powershell
Remove-NBBenchmarkTask 'Nightly core'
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

-Name takes it from the pipeline by property name (Name, Task, TaskName).

## OUTPUTS

### System.Void

## NOTES

Asks for confirmation before it changes anything, and supports -WhatIf; -Confirm:$false skips the prompt in a script.

## RELATED LINKS

- [New-NBBenchmarkTask](New-NBBenchmarkTask.md)
- [Set-NBBenchmarkTask](Set-NBBenchmarkTask.md)
- [Start-NBBenchmarkTask](Start-NBBenchmarkTask.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
