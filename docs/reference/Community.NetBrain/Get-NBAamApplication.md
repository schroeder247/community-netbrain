---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBAamApplication.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBAamApplication
---

# Get-NBAamApplication

## SYNOPSIS

Gets an AAM application with the devices it runs on, by id or name (R12.1 and later).

## SYNTAX

### ById (Default)

```
Get-NBAamApplication [-Id] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### ByName

```
Get-NBAamApplication -Name <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

By -Id, from the pipeline or as the first argument, or by -Name. Writes the application with its devices and their weights.

## EXAMPLES

### Example 1: Get an application by name

Writes the application with the devices it runs on.

```powershell
Get-NBAamApplication -Name Payroll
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

The application's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- ApplicationId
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Id takes it from the pipeline by property name (Id, ApplicationId).

## OUTPUTS

### Community.NetBrain.Aam.NetBrainAamApplication

Represents an AAM application: a name, and the devices it runs on with their weights.

## NOTES

## RELATED LINKS

- [New-NBAamApplication](New-NBAamApplication.md)
- [Remove-NBAamApplication](Remove-NBAamApplication.md)
- [Set-NBAamApplication](Set-NBAamApplication.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
