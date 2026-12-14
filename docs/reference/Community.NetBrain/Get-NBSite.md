---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBSite.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBSite
---

# Get-NBSite

## SYNOPSIS

Gets a site, or every site under it.

## SYNTAX

### ByPath (Default)

```
Get-NBSite [[-Path] <NetBrainSitePath>] [-Recurse] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

### ById

```
Get-NBSite -SiteId <string> [-Recurse] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the site by full path or by id; the root site, My Network, when neither is given. With -Recurse, answers every site under a container site (NetBrain's child sites), each with the ids of its own children.

## EXAMPLES

### Example 1: Get the whole site tree

```powershell
Get-NBSite -Recurse
```

### Example 2: Get the sites under a region

```powershell
Get-NBSite 'My Network/US' -Recurse | Where-Object Type -eq 'Leaf'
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

### -Path

The site's full path, such as 'My Network/EMEA/Berlin'.

```yaml
Type: Community.NetBrain.Sites.NetBrainSitePath
DefaultValue: ''
SupportsWildcards: false
Aliases:
- SitePath
ParameterSets:
- Name: ByPath
  Position: 0
  IsRequired: false
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Recurse

Answers every site under the site instead of the site itself.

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

### -SiteId

The site's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ById
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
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

-SiteId takes it from the pipeline by property name (SiteId).

### Community.NetBrain.Sites.NetBrainSitePath

-Path takes it from the pipeline by value or by property name (Path, SitePath).

## OUTPUTS

### Community.NetBrain.Sites.NetBrainSite

Represents a site in NetBrain's site tree (`GET /V1/CMDB/Sites/SiteInfo` and `/ChildSites`).

## NOTES

## RELATED LINKS

- [New-NBSite](New-NBSite.md)
- [Remove-NBSite](Remove-NBSite.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
