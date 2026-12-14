---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDownloadLibrary.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDownloadLibrary
---

# Get-NBDownloadLibrary

## SYNOPSIS

Gets the NetBrain Download libraries visible in the domain, newest first (R13.0.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBDownloadLibrary [[-Name] <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Name narrows to the library of that exact name, case ignored. Needs Shared Resource Management in the current domain.

## EXAMPLES

### Example 1: List the NetBrain Download libraries

Lists the libraries newest first.

```powershell
Get-NBDownloadLibrary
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

### -Name

The library's name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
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

## OUTPUTS

### Community.NetBrain.DownloadLibraries.NetBrainDownloadLibrary

Represents a NetBrain Download library visible in the domain, such as an assessment library.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [Install-NBDownloadLibrary](Install-NBDownloadLibrary.md)
- [Uninstall-NBDownloadLibrary](Uninstall-NBDownloadLibrary.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
