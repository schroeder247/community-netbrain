---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Save-NBFile.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Save-NBFile
---

# Save-NBFile

## SYNOPSIS

Downloads a file, or a whole folder, from NetBrain's file tree (R11.1b and later).

## SYNTAX

### __AllParameterSets

```
Save-NBFile [-Id] <string> [-Path] <string> [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Takes the item from Get-NBFile through the pipeline (its Id), or a folder's id from Resolve-NBFolder. -Path is a file, overwritten, or an existing folder, where the file gets the name NetBrain gives it. Writes its FileInfo; NetBrain's refusal leaves no file.

## EXAMPLES

### Example 1: Download a folder

```powershell
Save-NBFile (Resolve-NBFolder Public/OpenTopo) -Path ./opentopo
```

### Example 2: Download the maps of a folder

Pipes each map, whose Id binds.

```powershell
Get-NBFile -FolderPath Public/OpenTopo -Type Map | Save-NBFile -Path ./maps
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

### -Id

The file's or folder's id in the file tree.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- FileId
- FolderId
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

### -Path

The file to write, or a folder to write it in.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 1
  IsRequired: true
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

### System.String

-Id takes it from the pipeline by value or by property name (Id, FileId, FolderId).

## OUTPUTS

### System.IO.FileInfo

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Get-NBFile](Get-NBFile.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
