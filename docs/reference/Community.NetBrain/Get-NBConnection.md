---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBConnection.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBConnection
---

# Get-NBConnection

## SYNOPSIS

Lists this session's NetBrain connections.

## SYNTAX

### __AllParameterSets

```
Get-NBConnection [-Current] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

With -Current, only the one commands use when -Connection is left out.

## EXAMPLES

### Example 1: List this session's connections

```powershell
Get-NBConnection
```

### Example 2: Show the current connection

```powershell
Get-NBConnection -Current
```

## PARAMETERS

### -Current

Only the current connection.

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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### Community.NetBrain.PowerShell.NetBrainConnection

Represents a connection `Connect-NBServer` made: one NetBrain server, its client and the service of its release family. Commands take it with `-Connection` (alias `-Session`) or use the current one.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
