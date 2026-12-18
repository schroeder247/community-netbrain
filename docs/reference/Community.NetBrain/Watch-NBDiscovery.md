---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Watch-NBDiscovery.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Watch-NBDiscovery
---

# Watch-NBDiscovery

## SYNOPSIS

Follows a discovery task live: its state, each device's access log line by line, and what each run found, failures flagged.

## SYNTAX

### __AllParameterSets

```
Watch-NBDiscovery [-Task] <string> [-Start] [-Failures] [-PollIntervalSec <int>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Writes NetBrainDiscoveryStatusChange, NetBrainDiscoveryLogLine and NetBrainDiscoveryDeviceOutcome objects; filter them by type, or use -Failures for the devices a run could not reach. Without -Start it follows the task's runs until Ctrl+C. With -Start it runs the task now and ends when that run ends.

## EXAMPLES

### Example 1: Run a discovery task and follow it to the end

```powershell
Watch-NBDiscovery 'Nightly core' -Start
```

Writes the task's state, each device's access log line by line, and one outcome per device once the run ends.

### Example 2: List only the devices the run could not reach

```powershell
Watch-NBDiscovery 'Nightly core' -Start -Failures | ForEach-Object Result |
    Format-Table ManagementIp, Hostname, Failures, Ping, Config, TelnetSsh
```

### Example 3: Follow scheduled runs and write failures to a log file

```powershell
Watch-NBDiscovery 'Nightly core' -Failures |
    ForEach-Object { '{0:u} {1} {2}' -f $_.Time, $_.Result.ManagementIp, $_.Result.Failures } |
    Add-Content discovery-failures.log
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

### -Failures

Writes only the devices whose ping, configuration or Telnet/SSH check failed.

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

### -Start

Runs the task now, and ends when that run ends.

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

### -Task

The task, by name or id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Name
- Id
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

### System.String

-Task takes it from the pipeline by property name (Task, Name, Id).

## OUTPUTS

### Community.NetBrain.Discovery.NetBrainDiscoveryStatusChange

The discovery task's state changed; the first poll always reports the state it finds.

### Community.NetBrain.Discovery.NetBrainDiscoveryLogLine

A device's live access log gained a line while the run went on.

### Community.NetBrain.Discovery.NetBrainDiscoveryDeviceOutcome

A run ended, and this is what it found at one address; Failures names any check that failed.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
