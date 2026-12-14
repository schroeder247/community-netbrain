---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Import-NBAamPath.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Import-NBAamPath
---

# Import-NBAamPath

## SYNOPSIS

Adds many paths, to applications named by name, in one call (R12.1 and later).

## SYNTAX

### __AllParameterSets

```
Import-NBAamPath -InputObject <psobject> [-Overwrite] [-Connection <NetBrainConnection>] [-WhatIf]
 [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Takes objects through the pipeline, such as the rows of Import-Csv, with Application, Name, Source and Destination, and optionally SourcePort, DestinationPort, Protocol and Group. Of duplicates NetBrain keeps the first; -Overwrite updates paths of the same name. Writes each path added.

## EXAMPLES

### Example 1: Add paths from a CSV file

Each row names its application, the path and its two ends; the file's columns are Application, Name, Source and Destination.

```powershell
Import-Csv ./aam-paths.csv | Import-NBAamPath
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

### -InputObject

A path: an object with Application, Name, Source and Destination.

```yaml
Type: System.Management.Automation.PSObject
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Overwrite

Updates paths of the same name.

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

### System.Management.Automation.PSObject

-InputObject takes it from the pipeline by value.

## OUTPUTS

### Community.NetBrain.Aam.NetBrainAamBatchPath

Represents a path a batch added, with its application; golden path and verification state stay in AdditionalProperties.

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Add-NBAamPath](Add-NBAamPath.md)
- [Get-NBAamPath](Get-NBAamPath.md)
- [Remove-NBAamPath](Remove-NBAamPath.md)
- [Set-NBAamPath](Set-NBAamPath.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
