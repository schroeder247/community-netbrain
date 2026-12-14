---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDownloadLibraryStatus.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDownloadLibraryStatus
---

# Get-NBDownloadLibraryStatus

## SYNOPSIS

Gets whether an install or uninstall of a NetBrain Download library is running: Idle, Installing or Uninstalling (R13.0.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBDownloadLibraryStatus [-LibraryId] <string> [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Takes a library from Get-NBDownloadLibrary through the pipeline (its Id). An install or uninstall is refused while another is running, so check for Idle first; Install-NBDownloadLibrary -Wait follows one to its end.

## EXAMPLES

### Example 1: Check whether an install is running

```powershell
Get-NBDownloadLibrary 'Golden Config Baseline' | Get-NBDownloadLibraryStatus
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

### -LibraryId

The library's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Id
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
  ValueFromPipeline: true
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

-LibraryId takes it from the pipeline by value or by property name (LibraryId, Id).

## OUTPUTS

### Community.NetBrain.DownloadLibraries.NetBrainDownloadActivity

What is running on a NetBrain Download library.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
