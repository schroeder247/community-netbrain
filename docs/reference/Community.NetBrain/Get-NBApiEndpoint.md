---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBApiEndpoint.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBApiEndpoint
---

# Get-NBApiEndpoint

## SYNOPSIS

Lists the endpoints NetBrain documents, and which release families document each.

## SYNTAX

### __AllParameterSets

```
Get-NBApiEndpoint [[-Name] <string>] [-ServiceVersion <NetBrainServiceVersion>] [-All]
 [-Area <string>] [-Path <string>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Read from NetBrain's documentation at the commits the module pins. Pipe an entry to Invoke-NBApi to call it (fill in its path parameters first). With a connection and no -ServiceVersion, lists what the connected server's family documents.

## EXAMPLES

### Example 1: List what an area documents

Lists the Site Management endpoints your server's release documents.

```powershell
Get-NBApiEndpoint -Area 'Site Management'
```

### Example 2: See which releases document an endpoint

-All lists endpoints of every release family, not only the connected server's.

```powershell
Get-NBApiEndpoint -Path /V1/CMDB/Topology/Devices/Neighbors -All | Format-List Method, Path, ServiceVersions
```

## PARAMETERS

### -All

Every family's endpoints, ignoring the current connection.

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

### -Area

The documentation area, such as 'Site Management'; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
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

### -Name

The page name, such as 'Get Site Devices'; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Path

The path; wildcards allowed.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: true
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

### -ServiceVersion

Only what this family documents.

```yaml
Type: System.Nullable`1[Community.NetBrain.NetBrainServiceVersion]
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

### Community.NetBrain.Catalog.NetBrainEndpoint

Represents one documented NetBrain endpoint and the releases that document it.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
