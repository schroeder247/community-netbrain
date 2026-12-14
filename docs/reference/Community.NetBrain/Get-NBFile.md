---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBFile.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBFile
---

# Get-NBFile

## SYNOPSIS

Gets the items of a folder in NetBrain's file tree: folders, maps, dashboards and uploaded files.

## SYNTAX

### Folder (Default)

```
Get-NBFile [[-FolderId] <string>] [-Type <NetBrainFileType[]>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

### Path

```
Get-NBFile -FolderPath <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

By -FolderId (the public root folder when left out), narrowed by -Type; or, from R11.1b, the files in a folder named by -FolderPath, such as Public/OpenTopo. Pipe files to Save-NBFile.

## EXAMPLES

### Example 1: List a folder by path

```powershell
Get-NBFile -FolderPath Public/OpenTopo
```

### Example 2: List the maps of a folder

```powershell
Get-NBFile (Resolve-NBFolder Public/OpenTopo) -Type Map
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

### -FolderId

The folder's id; the public root folder when left out.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Folder
  Position: 0
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -FolderPath

The folder's path, such as Public/OpenTopo (R11.1b and later).

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Path
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Type

The kinds to list: Folder, Map, Dashboard, WindowsFile; every kind when left out.

```yaml
Type: Community.NetBrain.Files.NetBrainFileType[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Folder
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

### Community.NetBrain.Files.NetBrainFileItem

Represents a folder, map, dashboard or file in NetBrain's file tree.

## NOTES

## RELATED LINKS

- [Save-NBFile](Save-NBFile.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
