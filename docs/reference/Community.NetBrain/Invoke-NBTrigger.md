---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Invoke-NBTrigger.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Invoke-NBTrigger
---

# Invoke-NBTrigger

## SYNOPSIS

Triggers a diagnosis through a NetBrain API stub and writes the map it opened.

## SYNTAX

### __AllParameterSets

```
Invoke-NBTrigger [-StubName] <string> -TenantId <string> -DomainId <string> -User <string>
 [-TriggeredBy <string>] [-UserId <string>] [-Device <string>] [-Interface <string>]
 [-StubMode <NetBrainTriggerStubMode>] [-MaxWaiting <timespan>] [-Map <NetBrainTriggerMap>]
 [-Setting <hashtable>] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Map picks how the map opens, one object per mode NetBrain documents, such as [Community.NetBrain.Triggers.NetBrainTriggerSiteMap]@{ Device = 'SW4' } or [Community.NetBrain.Triggers.NetBrainTriggerPathMap]@{ Source = 'R3'; Destination = 'R2' }; the stub's trigger type must match it. -Setting adds further sections by NetBrain's names (ping_settings, retrieve_settings, incident_setting and the like) as hashtables. Pipe the result to Export-NBMap.

## EXAMPLES

### Example 1: Trigger a diagnosis on a device's site map

Runs an API stub for a device and opens the map on the device's site.

```powershell
$tenant = Get-NBTenant -Name 'Initial Tenant'
$domain = Get-NBDomain -Tenant $tenant.Id -Name Production
Invoke-NBTrigger -StubName 'Interface down' -TenantId $tenant.Id -DomainId $domain.Id -User admin -Device core1 `
    -Map ([Community.NetBrain.Triggers.NetBrainTriggerSiteMap]@{ Device = 'core1' })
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

### -Device

The device the diagnosis is about.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Hostname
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

### -DomainId

The domain's id (Get-NBDomain).

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Interface

The device's interface the diagnosis is about.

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
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Map

How the map opens: a NetBrainTriggerDeviceMap, NetBrainTriggerSiteMap, NetBrainTriggerExistingMap, NetBrainTriggerPathMap, NetBrainTriggerEmptyMap, NetBrainTriggerLegacyContextMap, NetBrainTriggerAciContextMap, NetBrainTriggerQappMap or NetBrainTriggerDevicesMap, or a hashtable whose Mode names one, such as @{ Mode = 'MultipleDevices'; Devices = 'core1', 'core2' }.

```yaml
Type: Community.NetBrain.Triggers.NetBrainTriggerMap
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

### -MaxWaiting

How long a real-time diagnosis that has not run waits before it turns on demand, such as 2h or 1d; a bare number is hours. NetBrain takes whole hours, so it is rounded up.

```yaml
Type: System.Nullable`1[System.TimeSpan]
DefaultValue: ''
SupportsWildcards: false
Aliases:
- MaxWaitingHours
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

### -Setting

Further sections of the body by NetBrain's names, such as @{ ping_settings = @(@{ source_type = 2; source = 'R1'; destination = '10.0.0.1' }) }.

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

### -StubMode

Whether the diagnosis runs now or when a user opens it.

```yaml
Type: System.Nullable`1[Community.NetBrain.Triggers.NetBrainTriggerStubMode]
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

### -StubName

The API stub, as set up in NetBrain's API Stub Manager.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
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

### -TenantId

The tenant's id (Get-NBTenant).

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -TriggeredBy

Who or what triggered the diagnosis; -User when left out.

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

### -User

The NetBrain user the diagnosis runs as; authentication-server\user for an external account.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -UserId

The user's id.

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

-StubName takes it from the pipeline by property name (StubName). -TenantId takes it from the pipeline by property name (TenantId). -DomainId takes it from the pipeline by property name (DomainId). -Device takes it from the pipeline by property name (Device, Hostname). -Interface takes it from the pipeline by property name (Interface).

## OUTPUTS

### Community.NetBrain.Triggers.NetBrainTriggerResult

Represents the map a triggered diagnosis opened (`POST /V1/Triggers/Run`).

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
