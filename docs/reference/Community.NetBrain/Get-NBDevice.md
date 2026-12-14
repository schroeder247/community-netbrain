---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDevice.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDevice
---

# Get-NBDevice

## SYNOPSIS

Gets devices from NetBrain's inventory, filtered by NetBrain.

## SYNTAX

### __AllParameterSets

```
Get-NBDevice [[-Hostname] <string[]>] [-ManagementIp <string[]>] [-Filter <hashtable>]
 [-AllAttributes] [-IgnoreCase] [-PageSize <int>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Devices stream as NetBrain pages them; Select-Object -First stops the paging. -Filter matches attributes (an AND of equalities, such as @{ vendor = 'Cisco'; site = 'My Network/HQ' }); -AllAttributes returns every attribute, customized ones included.

## EXAMPLES

### Example 1: Get devices by hostname

```powershell
Get-NBDevice core1, core2
```

### Example 2: Filter devices by attribute

NetBrain filters; nothing is fetched to be thrown away. Paging stops when Select-Object has what it needs.

```powershell
Get-NBDevice -Filter @{ vendor = 'Cisco'; site = 'My Network/US/HQ' } | Select-Object -First 10
```

### Example 3: Export the inventory with every attribute

```powershell
Get-NBDevice -AllAttributes | Export-Csv ./inventory.csv -NoTypeInformation
```

## PARAMETERS

### -AllAttributes

Returns every attribute of each device.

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

### -Filter

Attribute values to match, all of them.

```yaml
Type: System.Collections.Hashtable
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

### -Hostname

Hostnames to match, also piped in as strings (Find-NBDevice core | Get-NBDevice). A name with wildcards (core*) is matched without regard to case on the devices NetBrain lists for the other parameters, so it reads every device of the domain unless -ManagementIp or -Filter narrows them.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: true
Aliases:
- Name
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: false
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -IgnoreCase

Matches hostnames without regard to case.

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

### -ManagementIp

Management IP addresses to match.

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

### -PageSize

How many devices to ask for per page, 10 to 100: the range NetBrain accepts.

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

### System.String[]

-Hostname takes it from the pipeline by value or by property name (Hostname, Name). -ManagementIp takes it from the pipeline by property name (ManagementIp, Ip, MgmtIp).

## OUTPUTS

### Community.NetBrain.Devices.NetBrainDevice

Represents a device in NetBrain's inventory. R12 renamed the reply's fields (`name`, `subTypeName`, `fDiscoveryTime` for `hostname`, `deviceTypeName`, `firstDiscoverTime`); this type reads both.

## NOTES

## RELATED LINKS

- [Find-NBDevice](Find-NBDevice.md)
- [Remove-NBDevice](Remove-NBDevice.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
