---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceData.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceData
---

# Get-NBDeviceData

## SYNOPSIS

Gets a device's configuration, a data table or a CLI command's output from the current baseline.

## SYNTAX

### Configuration (Default)

```
Get-NBDeviceData [[-Hostname] <string>] [-ManagementIp <ipaddress>] [-Configuration]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### Table

```
Get-NBDeviceData [[-Hostname] <string>] -Table <string> [-ManagementIp <ipaddress>] [-Vrf <string>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### Command

```
Get-NBDeviceData [[-Hostname] <string>] -Command <string> [-ManagementIp <ipaddress>]
 [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

The configuration unless -Table or -Command says otherwise. NetBrain has the data only once a benchmark retrieved it; a command matches exactly ('sh ver' is not 'show version').

## EXAMPLES

### Example 1: Read a device's routing table

Reads the table from the current baseline, as a benchmark last retrieved it.

```powershell
Get-NBDeviceData core1 -Table routeTable
```

### Example 2: Read a command's output

The command must match the one the benchmark ran exactly.

```powershell
Get-NBDeviceData core1 -Command 'show version'
```

## PARAMETERS

### -Command

Reads this CLI command's output.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Command
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Configuration

Reads the configuration file (the default).

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Configuration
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

The device's hostname.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -ManagementIp

The device's management IP address.

```yaml
Type: System.Net.IPAddress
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

### -Table

Reads this data table: routeTable, arpTable, macTable, cdpTable, stpTable, bgpNbrTable or an NCT table's name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TableName
ParameterSets:
- Name: Table
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Vrf

The VRF, for the tables that have one.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Table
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

-Hostname takes it from the pipeline by property name (Hostname).

### System.Net.IPAddress

-ManagementIp takes it from the pipeline by property name (ManagementIp, Ip, MgmtIp).

## OUTPUTS

### Community.NetBrain.Devices.NetBrainDeviceData

Represents current-baseline data of a device as NetBrain last retrieved it.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
