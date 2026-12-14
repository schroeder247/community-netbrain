---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBPlugin.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBPlugin
---

# Get-NBPlugin

## SYNOPSIS

Gets a private plugin with its source files and full path, by id or path (R13).

## SYNTAX

### ById (Default)

```
Get-NBPlugin [-Id] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### ByPath

```
Get-NBPlugin -Path <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Path must be the full path NetBrain answers, ?domainId= suffix included. Pipe the plugin to Start-NBPlugin, or use its Path in Set-NBPluginSchedule.

## EXAMPLES

### Example 1: Get a plugin by path

```powershell
Get-NBPlugin -Path 'Shared/Plugins/Collect inventory'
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

The plugin's id.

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

### -Path

The plugin's full path.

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

-Id takes it from the pipeline by property name (Id).

## OUTPUTS

### Community.NetBrain.Plugins.NetBrainPlugin

Represents a private plugin: its path, input settings and source files.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [Set-NBPlugin](Set-NBPlugin.md)
- [Start-NBPlugin](Start-NBPlugin.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
