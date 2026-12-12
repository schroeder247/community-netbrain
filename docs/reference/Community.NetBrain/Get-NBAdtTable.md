---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBAdtTable.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBAdtTable
---

# Get-NBAdtTable

## SYNOPSIS

Gets a manual ADT (Automation Data Table) with its columns and rows, by id or path (R12.1 and later).

## SYNTAX

### ById (Default)

```
Get-NBAdtTable [-Id] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### ByPath

```
Get-NBAdtTable -Path <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

A manual ADT is one whose rows are filled by hand (Manual Input under Define Base Table). Get-NBAdtRow writes its rows as objects.

## EXAMPLES

### Example 1: Get a table by path

Writes the table with its columns and rows.

```powershell
Get-NBAdtTable -Path 'Shared/Inventory/Circuits'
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

### -Id

The table's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ById
  Position: 0
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Path

The table's path, such as 'Shared Tables/ADT Test1'.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ByPath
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

-Id takes it from the pipeline by value or by property name (Id).

## OUTPUTS

### Community.NetBrain.Adt.NetBrainAdtTable

Represents a manual ADT (Automation Data Table): its columns and rows.

## NOTES

## RELATED LINKS

- [Lock-NBAdtTable](Lock-NBAdtTable.md)
- [New-NBAdtTable](New-NBAdtTable.md)
- [Remove-NBAdtTable](Remove-NBAdtTable.md)
- [Unlock-NBAdtTable](Unlock-NBAdtTable.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
