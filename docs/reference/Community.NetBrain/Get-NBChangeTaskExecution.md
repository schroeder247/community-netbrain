---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBChangeTaskExecution.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBChangeTaskExecution
---

# Get-NBChangeTaskExecution

## SYNOPSIS

Gets a Change Management execution's state, node by node: whether its changes and rollbacks succeeded (R12.3 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBChangeTaskExecution [-TaskId] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the execution by the id Start-NBChangeTask wrote, or takes it through the pipeline (a task from Get-NBChangeTask carries its TaskId).

## EXAMPLES

### Example 1: Check how an execution went

Pipes a task, whose execution id binds to -TaskId, and lists each node's result.

```powershell
Get-NBChangeTask 5f2c0c1e-0d6a-4b1e-9c4a-3e8e1f6d7a21 | Get-NBChangeTaskExecution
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

### -TaskId

The execution's id.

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

-TaskId takes it from the pipeline by value or by property name (TaskId).

## OUTPUTS

### Community.NetBrain.ChangeManagement.NetBrainChangeExecution

Represents a Change Management execution's state, node by node (R12.3 and later).

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
