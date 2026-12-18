---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Watch-NBAuditLog.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Watch-NBAuditLog
---

# Watch-NBAuditLog

## SYNOPSIS

Follows NetBrain's audit log live: writes each entry as it is written, once (8.03 and later).

## SYNTAX

### __AllParameterSets

```
Watch-NBAuditLog [-Tenant <string>] [-Domain <string>] [-Module <string[]>] [-Since <datetime>]
 [-PollIntervalSec <int>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Runs until Ctrl+C, or until a command downstream such as Select-Object -First has enough. Only entries written after it starts are written, unless -Since asks for earlier ones first. -Tenant, -Domain and -Module narrow them. It polls every 30 seconds by default, reading back ten minutes each time so late entries are not missed.

## EXAMPLES

### Example 1: Follow sign-ins

```powershell
Watch-NBAuditLog -Module Login | Format-Table Time, UserName, IpAddress, Message
```

### Example 2: Replay today's entries, then keep following

```powershell
Watch-NBAuditLog -Since (Get-Date).Date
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

### -Domain

The domain, by id or name.

```yaml
Type: System.String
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

### -Module

The modules, such as Login or Device Management.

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

### -PollIntervalSec

Seconds between polls.

```yaml
Type: System.Int32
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

### -Since

Writes the entries since this time first. Times without a zone are local.

```yaml
Type: System.Nullable`1[System.DateTime]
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

### -Tenant

The tenant, by id or name.

```yaml
Type: System.String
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

### Community.NetBrain.AuditLogs.NetBrainAuditLog

Represents an audit log entry: who did what, from where, in which module.

## NOTES

## RELATED LINKS

- [Get-NBAuditLog](Get-NBAuditLog.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
