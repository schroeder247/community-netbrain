---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBDeviceSetting.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBDeviceSetting
---

# Get-NBDeviceSetting

## SYNOPSIS

Gets the settings NetBrain reaches devices with: front server, locks, CLI, SNMP and API servers.

## SYNTAX

### __AllParameterSets

```
Get-NBDeviceSetting [[-Hostname] <string[]>] [-ManagementIp <ipaddress[]>]
 [-Section <NetBrainDeviceSettingsSection>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Every device of the working domain, or those named by -Hostname (or piped from Get-NBDevice) or -ManagementIp. -Section reads only the CLI, SNMP or API server settings, each a call of its own. SNMP community strings come back in clear, as NetBrain answers them; CLI passwords do not come back.

## EXAMPLES

### Example 1: See how NetBrain reaches a device

```powershell
Get-NBDeviceSetting core1
```

### Example 2: Read the SNMP settings of a site's devices

```powershell
Get-NBSiteDevice 'My Network/US/HQ' | Get-NBDeviceSetting -Section Snmp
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

The devices by hostname.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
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

### -ManagementIp

The devices by management IP address.

```yaml
Type: System.Net.IPAddress[]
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

### -Section

Which settings: All (the default), Cli, Snmp or ApiServers.

```yaml
Type: Community.NetBrain.DeviceSettings.NetBrainDeviceSettingsSection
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

-Hostname takes it from the pipeline by value or by property name (Hostname).

## OUTPUTS

### Community.NetBrain.DeviceSettings.NetBrainDeviceSettings

Represents a device's shared settings as NetBrain reads them: those of the section asked for (NetBrainDeviceSettingsSection), the others $null.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
