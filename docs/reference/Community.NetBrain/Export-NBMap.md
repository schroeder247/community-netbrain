---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Export-NBMap.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Export-NBMap
---

# Export-NBMap

## SYNOPSIS

Exports a map to a file.

## SYNTAX

### __AllParameterSets

```
Export-NBMap [-Url] <uri> [-Path] <string> [-Format <NetBrainMapFormat>] [-Page <string[]>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Writes the map in NetBrain's xmap format, or as a Visio drawing with -Format Visio (-Page picks its pages), and writes the file's FileInfo. Overwrites the file. Pipe a map from Invoke-NBTrigger: its MapUrl is taken as relative to the server.

## EXAMPLES

### Example 1: Export a triggered diagnosis' map

Saves the map an API stub opened as a Visio file.

```powershell
$tenant = Get-NBTenant -Name 'Initial Tenant'
$domain = Get-NBDomain -Tenant $tenant.Id -Name Production
Invoke-NBTrigger -StubName 'Interface down' -TenantId $tenant.Id -DomainId $domain.Id -User admin -Device core1 |
    Export-NBMap -Path ./maps -Format Visio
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

### -Format

The file format; Xmap when left out.

```yaml
Type: Community.NetBrain.Maps.NetBrainMapFormat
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

### -Page

The map pages to export, for -Format Visio.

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

### -Path

The file to write.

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

### -Url

The map's address, such as https://netbrain.example.com/map.html?t=…&d=…&id=….

```yaml
Type: System.Uri
DefaultValue: ''
SupportsWildcards: false
Aliases:
- MapUrl
ParameterSets:
- Name: (All)
  Position: 0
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

### System.Uri

-Url takes it from the pipeline by property name (Url, MapUrl).

## OUTPUTS

### System.IO.FileInfo

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Remove-NBMap](Remove-NBMap.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
