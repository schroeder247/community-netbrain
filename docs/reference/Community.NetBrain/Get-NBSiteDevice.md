---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBSiteDevice.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBSiteDevice
---

# Get-NBSiteDevice

## SYNOPSIS

Gets the devices of a leaf site.

## SYNTAX

### ByPath (Default)

```
Get-NBSiteDevice [-Path] <NetBrainSitePath> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### ById

```
Get-NBSiteDevice -SiteId <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the site by full path or by id, or takes sites from Get-NBSite through the pipeline. NetBrain refuses the root and container sites.

## EXAMPLES

### Example 1: List a site's devices

```powershell
Get-NBSiteDevice 'My Network/US/HQ'
```

### Example 2: List the devices of every site under a region

Pipes each leaf site; its Path binds to -Path.

```powershell
Get-NBSite 'My Network/US' -Recurse | Where-Object Type -eq 'Leaf' | Get-NBSiteDevice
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

### Community.NetBrain.Devices.NetBrainDevice

Represents a device in NetBrain's inventory. R12 renamed the reply's fields (`name`, `subTypeName`, `fDiscoveryTime` for `hostname`, `deviceTypeName`, `firstDiscoverTime`); this type reads both.

## NOTES

## RELATED LINKS

- [Add-NBSiteDevice](Add-NBSiteDevice.md)
- [Remove-NBSiteDevice](Remove-NBSiteDevice.md)
- [Set-NBSiteDevice](Set-NBSiteDevice.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
