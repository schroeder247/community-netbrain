---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBAdtRow.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBAdtRow
---

# Get-NBAdtRow

## SYNOPSIS

Gets the rows of a manual ADT as objects, by the table's id or path (R12.1 and later).

## SYNTAX

### ById (Default)

```
Get-NBAdtRow [-Id] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### ByPath

```
Get-NBAdtRow -Path <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Writes each row as NetBrain sends it, an object with a property per column.

## EXAMPLES

### Example 1: Read a table's rows as objects

Each row is an object with one property per column, ready for Where-Object and Export-Csv.

```powershell
Get-NBAdtRow -Path 'Shared/Inventory/Circuits' | Export-Csv ./circuits.csv -NoTypeInformation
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

The table's path.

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

### System.Management.Automation.PSObject

## NOTES

## RELATED LINKS

- [Add-NBAdtRow](Add-NBAdtRow.md)
- [Remove-NBAdtRow](Remove-NBAdtRow.md)
- [Set-NBAdtRow](Set-NBAdtRow.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
