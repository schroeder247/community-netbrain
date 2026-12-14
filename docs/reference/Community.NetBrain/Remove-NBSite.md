---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Remove-NBSite.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Remove-NBSite
---

# Remove-NBSite

## SYNOPSIS

Deletes sites, and every site under them.

## SYNTAX

### ByPath (Default)

```
Remove-NBSite [-Path] <NetBrainSitePath> [-Rebuild] [-Connection <NetBrainConnection>] [-WhatIf]
 [-Confirm] [<CommonParameters>]
```

### ById

```
Remove-NBSite -SiteId <string> [-Rebuild] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names each site by full path or by id, or takes sites from Get-NBSite through the pipeline. All the sites of one command are deleted in one site transaction, committed together or not at all. Asks for confirmation unless -Confirm:$false.

## EXAMPLES

### Example 1: Delete a region and every site under it

```powershell
Remove-NBSite 'My Network/EU' -Rebuild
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

### Community.NetBrain.Sites.NetBrainSitePath

-Path takes it from the pipeline by value or by property name (Path, SitePath).

## OUTPUTS

### System.Void

## NOTES

Asks for confirmation before it changes anything, and supports -WhatIf; -Confirm:$false skips the prompt in a script.

## RELATED LINKS

- [Get-NBSite](Get-NBSite.md)
- [New-NBSite](New-NBSite.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
