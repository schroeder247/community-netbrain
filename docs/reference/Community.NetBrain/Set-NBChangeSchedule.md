---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Set-NBChangeSchedule.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Set-NBChangeSchedule
---

# Set-NBChangeSchedule

## SYNOPSIS

Moves a Change Management runbook's scheduled task, while it is waiting (8.02 and later).

## SYNTAX

### ByRunbook (Default)

```
Set-NBChangeSchedule [-RunbookId] <string> -ExecutionTime <datetime> -DoNotExecuteAfter <datetime>
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### ByTicket

```
Set-NBChangeSchedule -ExecutionTime <datetime> -DoNotExecuteAfter <datetime> -TicketId <string>
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the runbook by -RunbookId or by the -TicketId it is bound to. Times without a zone are local; they are sent in UTC. Writes the scheduled task as it is now.

## EXAMPLES

### Example 1: Move a scheduled run to tomorrow night

```powershell
$tomorrow = (Get-Date).Date.AddDays(1)
Set-NBChangeSchedule -TicketId CHG0031337 -ExecutionTime $tomorrow.AddHours(23) -DoNotExecuteAfter $tomorrow.AddDays(1).AddHours(2)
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

### -DoNotExecuteAfter

After when it may no longer start.

```yaml
Type: System.DateTime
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

### -ExecutionTime

When the runbook runs.

```yaml
Type: System.DateTime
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

### -RunbookId

The Change Management runbook's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ByRunbook
  Position: 0
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -TicketId

The id of the ticket the runbook is bound to.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ByTicket
  Position: Named
  IsRequired: true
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

-RunbookId takes it from the pipeline by property name (RunbookId).

## OUTPUTS

### Community.NetBrain.ChangeManagement.NetBrainChangeSchedule

Represents a Change Management runbook's scheduled task. Its times are read in any form NetBrain's examples answer, ISO 8601 or `2020/01/15`; one without a zone is UTC.

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Get-NBChangeSchedule](Get-NBChangeSchedule.md)
- [New-NBChangeSchedule](New-NBChangeSchedule.md)
- [Remove-NBChangeSchedule](Remove-NBChangeSchedule.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
