---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Watch-NBPluginLog.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Watch-NBPluginLog
---

# Watch-NBPluginLog

## SYNOPSIS

Follows a plugin run's log live: writes each entry as the run writes it, and ends when the run ends (R13).

## SYNTAX

### __AllParameterSets

```
Watch-NBPluginLog [-ExecutionId] <string> [-PollIntervalSec <int>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Takes a run from Start-NBPlugin through the pipeline (its ExecutionId). It polls every 3 seconds by default.

## EXAMPLES

### Example 1: Start a plugin and follow its log as it runs

```powershell
Start-NBPlugin 'Shared/Plugins/Collect inventory' | Watch-NBPluginLog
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

### -ExecutionId

The run's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-ExecutionId takes it from the pipeline by value or by property name (ExecutionId).

## OUTPUTS

### Community.NetBrain.Plugins.NetBrainPluginLogEntry

A plugin run's log entry.

## NOTES

## RELATED LINKS

- [Get-NBPluginLog](Get-NBPluginLog.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
