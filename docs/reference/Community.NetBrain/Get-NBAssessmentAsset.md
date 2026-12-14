---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBAssessmentAsset.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBAssessmentAsset
---

# Get-NBAssessmentAsset

## SYNOPSIS

Gets the Golden Assessment Library's assets: assessment features (AF) with their rules (AR), versions, status and relevant devices (R13.0.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBAssessmentAsset [-LibraryVersion <string[]>] [-AfId <string[]>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-LibraryVersion and -AfId narrow them; an asset must match both when both are given.

## EXAMPLES

### Example 1: List the library's assessment features

Writes each feature with its rules, versions and status.

```powershell
Get-NBAssessmentAsset | Sort-Object Name
```

## PARAMETERS

### -AfId

Assessment features' ids.

```yaml
Type: System.String[]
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

### -LibraryVersion

Library versions, such as 2.0, matched exactly.

```yaml
Type: System.String[]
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### Community.NetBrain.AssessmentLibrary.NetBrainAssessmentAsset

Represents an asset of the Golden Assessment Library: an assessment feature (AF) with its assessment rules (AR) as Children.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [Uninstall-NBAssessmentAsset](Uninstall-NBAssessmentAsset.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
