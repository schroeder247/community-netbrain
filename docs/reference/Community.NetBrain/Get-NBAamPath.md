---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBAamPath.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBAamPath
---

# Get-NBAamPath

## SYNOPSIS

Gets an AAM application path, by id or by the application's and path's names (R12.1 and later).

## SYNTAX

### ById (Default)

```
Get-NBAamPath [-Id] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### ByName

```
Get-NBAamPath -Application <string> -Name <string> [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

By -Id, from the pipeline or as the first argument, or by -Application and -Name together. Writes the path with its source, destination, ports and options.

## EXAMPLES

### Example 1: Get a path by its application's and its own name

```powershell
Get-NBAamPath -Application Payroll -Name 'Web to DB'
```

## PARAMETERS

### -Application

The application's name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ByName
  Position: Named
  IsRequired: true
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

### -Id

The path's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ById
  Position: 0
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Name

The path's name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ByName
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

-Id takes it from the pipeline by property name (Id).

## OUTPUTS

### Community.NetBrain.Aam.NetBrainAamPath

Represents an application path as NetBrain answers it.

## NOTES

## RELATED LINKS

- [Add-NBAamPath](Add-NBAamPath.md)
- [Import-NBAamPath](Import-NBAamPath.md)
- [Remove-NBAamPath](Remove-NBAamPath.md)
- [Set-NBAamPath](Set-NBAamPath.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
