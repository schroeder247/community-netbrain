---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Add-NBSiteDevice.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Add-NBSiteDevice
---

# Add-NBSiteDevice

## SYNOPSIS

Adds devices to a leaf site.

## SYNTAX

### ByPath (Default)

```
Add-NBSiteDevice [-Path] <NetBrainSitePath> [-Hostname] <string[]> [-Rebuild]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### ById

```
Add-NBSiteDevice [-Hostname] <string[]> -SiteId <string> [-Rebuild]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

By hostname; NetBrain marks them as added by hand and ignores hostnames it does not know. Piped devices are added in one call per site, in one site transaction for the whole command, committed together or not at all. Supports -WhatIf and -Confirm.

## EXAMPLES

### Example 1: Add devices to a site

Adds two devices to a leaf site and rebuilds the site.

```powershell
Add-NBSiteDevice -Path 'My Network/US/HQ' -Hostname core1, core2 -Rebuild
```

### Example 2: Add found devices to a site

Pipes the devices a search found.

```powershell
Get-NBDevice -Filter @{ vendor = 'Cisco'; model = 'ISR4451' } | Add-NBSiteDevice -Path 'My Network/US/Branches'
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

### -Hostname

The devices' hostnames.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 1
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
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
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Rebuild

Has NetBrain rebuild the sites when the changes are committed; a dynamic search fills its site only then.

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

-SiteId takes it from the pipeline by property name (SiteId).

### System.String[]

-Hostname takes it from the pipeline by value or by property name (Hostname).

### Community.NetBrain.Sites.NetBrainSitePath

-Path takes it from the pipeline by property name (Path, SitePath).

## OUTPUTS

### System.Void

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Get-NBSiteDevice](Get-NBSiteDevice.md)
- [Remove-NBSiteDevice](Remove-NBSiteDevice.md)
- [Set-NBSiteDevice](Set-NBSiteDevice.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
