---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDiscoveryLiveLog.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDiscoveryLiveLog
---

# Get-NBDiscoveryLiveLog

## SYNOPSIS

Gets the live access log of each device a discovery task reached.

## SYNTAX

### __AllParameterSets

```
Get-NBDiscoveryLiveLog [-Task] <string> [-ManagementIp <string[]>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-ManagementIp limits the logs to those addresses. Use it to see why a device's Telnet, SSH or SNMP access failed.

## EXAMPLES

### Example 1: Read why discovery could not log in to devices

Reads the log of every device the task's last run reached.

```powershell
Get-NBDiscoveryLiveLog 'Nightly core'
```

### Example 2: Read the logs of the devices that failed Telnet/SSH

Pipes the failed results, so each one's address binds to -ManagementIp.

```powershell
Get-NBDiscoveryResult 'Nightly core' | Where-Object TelnetSsh -ne 'Success' | Get-NBDiscoveryLiveLog -Task 'Nightly core'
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

### -ManagementIp

Only these addresses.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Ip
- MgmtIp
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Task takes it from the pipeline by property name (Task, Name, Id).

### System.String[]

-ManagementIp takes it from the pipeline by property name (ManagementIp, Ip, MgmtIp).

## OUTPUTS

### Community.NetBrain.Discovery.NetBrainDiscoveryLiveLog

Represents the live access log of one device in a discovery run.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
