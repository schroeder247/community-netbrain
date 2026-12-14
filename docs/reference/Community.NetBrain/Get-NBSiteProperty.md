---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBSiteProperty.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBSiteProperty
---

# Get-NBSiteProperty

## SYNOPSIS

Gets a site's properties (R11 and later).

## SYNTAX

### ByPath (Default)

```
Get-NBSiteProperty [-Path] <NetBrainSitePath> [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

### ById

```
Get-NBSiteProperty -SiteId <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Region, location, contact, site type, description and customized fields, with the site's path and id, so they pipe into Set-NBSiteProperty. Names the site by full path or by id, or takes sites from Get-NBSite through the pipeline.

## EXAMPLES

### Example 1: Read a site's properties

```powershell
Get-NBSiteProperty 'My Network/US/HQ'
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
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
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

### Community.NetBrain.Sites.NetBrainSiteProperties

Represents a site's descriptive properties (R11 and later): read with GetPropertiesAsync, written with SetPropertiesAsync. Name and DeviceCount are NetBrain's to keep: they are read, never written.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainVersion error before sending anything.

## RELATED LINKS

- [Set-NBSiteProperty](Set-NBSiteProperty.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
