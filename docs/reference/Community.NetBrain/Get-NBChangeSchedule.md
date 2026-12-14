---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBChangeSchedule.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBChangeSchedule
---

# Get-NBChangeSchedule

## SYNOPSIS

Gets a Change Management runbook's scheduled task (8.02 and later).

## SYNTAX

### ByRunbook (Default)

```
Get-NBChangeSchedule [-RunbookId] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### ByTicket

```
Get-NBChangeSchedule -TicketId <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the runbook by -RunbookId or by the -TicketId it is bound to. Times are as NetBrain writes them.

## EXAMPLES

### Example 1: Get a runbook's scheduled task by ticket

```powershell
Get-NBChangeSchedule -TicketId CHG0031337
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

## RELATED LINKS

- [New-NBChangeSchedule](New-NBChangeSchedule.md)
- [Remove-NBChangeSchedule](Remove-NBChangeSchedule.md)
- [Set-NBChangeSchedule](Set-NBChangeSchedule.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
