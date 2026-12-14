---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDiscoveryTask.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDiscoveryTask
---

# Get-NBDiscoveryTask

## SYNOPSIS

Gets discovery tasks.

## SYNTAX

### __AllParameterSets

```
Get-NBDiscoveryTask [[-Name] <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Name filters, wildcards allowed.

## EXAMPLES

### Example 1: List discovery tasks

```powershell
Get-NBDiscoveryTask
```

### Example 2: Get the nightly tasks

```powershell
Get-NBDiscoveryTask 'Nightly*'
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

### -Name

The task name; wildcards allowed.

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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### Community.NetBrain.Discovery.NetBrainDiscoveryTask

Represents a discovery task (`GET /V1/CMDB/Discovery/Tasks`).

## NOTES

## RELATED LINKS

- [New-NBDiscoveryTask](New-NBDiscoveryTask.md)
- [Remove-NBDiscoveryTask](Remove-NBDiscoveryTask.md)
- [Start-NBDiscoveryTask](Start-NBDiscoveryTask.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
