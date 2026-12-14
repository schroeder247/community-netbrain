---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceDataTable.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceDataTable
---

# Get-NBDeviceDataTable

## SYNOPSIS

Gets a device's data table from the current baseline, one object per row (R12.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBDeviceDataTable [[-Hostname] <string>] [-Table] <string> [-ManagementIp <ipaddress>]
 [-Vrf <string>] [-SubTable <string>] [-PageSize <int>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Each row's properties are the table's columns. Name the device by -Hostname or -ManagementIp; with devices from the pipeline, name the table too (-Table arpTable), as a first unnamed value would be taken for the hostname. Every row is read in one call unless -PageSize asks for pages, which are then written as they arrive.

## EXAMPLES

### Example 1: Read a data table as rows

Writes one object per row.

```powershell
Get-NBDeviceDataTable core1 arpTable | Select-Object -First 10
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

### -PageSize

How many rows to read per call; every row in one call when left out.

```yaml
Type: System.Nullable`1[System.Int32]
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

### -SubTable

The sub-table of an NCT table.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- SubTableName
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

### -Table

The table: routeTable, arpTable, macTable, cdpTable, stpTable, bgpNbrTable or an NCT table's name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TableName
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

### -Vrf

The VRF, for the tables that have one.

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

### System.String

-Hostname takes it from the pipeline by property name (Hostname).

### System.Net.IPAddress

-ManagementIp takes it from the pipeline by property name (ManagementIp, Ip, MgmtIp).

## OUTPUTS

### System.Management.Automation.PSObject

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainVersion error before sending anything.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
