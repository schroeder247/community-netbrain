---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBChangeTask.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBChangeTask
---

# Get-NBChangeTask

## SYNOPSIS

Gets a Change Management task: its name, creator, approver, executor and execution id (R12.3 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBChangeTask [-RunbookId] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the task by its runbook id, or takes tasks from New-NBChangeTask through the pipeline.

## EXAMPLES

### Example 1: Get a Change Management task

Writes the task's name, creator, approver, executor and execution id.

```powershell
Get-NBChangeTask 5f2c0c1e-0d6a-4b1e-9c4a-3e8e1f6d7a21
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

### -RunbookId

The task's runbook id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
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

-RunbookId takes it from the pipeline by property name (RunbookId).

## OUTPUTS

### Community.NetBrain.ChangeManagement.NetBrainChangeTask

Represents a Change Management task as NetBrain reads it (R12.3 and later).

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [New-NBChangeTask](New-NBChangeTask.md)
- [Remove-NBChangeTask](Remove-NBChangeTask.md)
- [Start-NBChangeTask](Start-NBChangeTask.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
