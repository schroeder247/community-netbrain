---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Start-NBTriggeredDiagnosis.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Start-NBTriggeredDiagnosis
---

# Start-NBTriggeredDiagnosis

## SYNOPSIS

Triggers a NetBrain diagnosis from a third-party event (TAF, R10.1 and later): by incident type, a Triggered Diagnosis named by hand, or an incident type's diagnosis run directly.

## SYNTAX

### __AllParameterSets

```
Start-NBTriggeredDiagnosis [-Data] <Object> [-Source <string>] [-Category <string>]
 [-IncidentId <string>] [-TaskId <string>] [-TicketId <string>] [-AccessCode <string>]
 [-DiagnosisId <string>] [-Parameter <IDictionary>] [-IncidentTypeName <string>] [-Wait]
 [-PollInterval <timespan>] [-Timeout <timespan>] [-Scope <string>] [-TenantId <string>]
 [-DomainId <string>] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Data is the event's raw data: a hashtable, an object or JSON text. With neither -DiagnosisId nor -IncidentTypeName, NetBrain matches the event to an incident type (Auto Trigger); NetBrain answers success even when nothing matches. -DiagnosisId triggers that definition by hand with -Parameter (Get-NBTriggeredDiagnosisDefinition lists them) and needs -Source. -IncidentTypeName runs that type's diagnosis directly. Writes the incident and task; with -Wait, follows the task and writes its results.

## EXAMPLES

### Example 1: Send an event and let NetBrain match it

NetBrain matches the event to an incident type; -Wait follows the task to its results.

```powershell
Start-NBTriggeredDiagnosis @{ host = 'core1'; message = 'BGP neighbor 10.0.0.2 down' } -Wait
```

### Example 2: Trigger a diagnosis by hand

```powershell
$diagnosis = Get-NBTriggeredDiagnosisDefinition Diagnosis | Where-Object Name -eq 'BGP check'
Start-NBTriggeredDiagnosis @{ host = 'core1' } -DiagnosisId $diagnosis.Id -Source https://example.service-now.com -Parameter @{ device = 'core1' }
```

## PARAMETERS

### -AccessCode

The access code a new incident gets (R11.1b and later); NetBrain makes one up when left out.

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

### -Category

The category of that IT System Mapping.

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

### -Data

The event's raw data: a hashtable, an object or JSON text.

```yaml
Type: System.Object
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
  ValueFromPipeline: true
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -DiagnosisId

A Triggered Diagnosis definition to trigger by hand.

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

### -DomainId

The domain's id.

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

### -IncidentId

An existing NetBrain incident to add to.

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

### -IncidentTypeName

An incident type whose diagnosis to run directly, skipping the lookup.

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

### -Parameter

The definition's parameters, as a hashtable of names and values, with -DiagnosisId.

```yaml
Type: System.Collections.IDictionary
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

### -PollInterval

How long to pause between state checks while waiting, such as 30s; a bare number is seconds. 5 seconds when left out.

```yaml
Type: System.TimeSpan
DefaultValue: ''
SupportsWildcards: false
Aliases:
- PollIntervalSec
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

### -Scope

The third-party scope, as Domain Mapping in System Management names it; NetBrain needs it, or -TenantId and -DomainId, when it has more than one domain.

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

### -Source

The source address of an IT System Mapping in System Management; needed with -DiagnosisId.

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

### -TaskId

The task id an earlier trigger wrote, whose incident type to use again.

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

### -TenantId

The tenant's id.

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

### -TicketId

The third-party ticket's id, recorded with the raw data.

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

### -Timeout

How long to wait in all, such as 30m; a bare number is seconds. 30 minutes when left out.

```yaml
Type: System.TimeSpan
DefaultValue: ''
SupportsWildcards: false
Aliases:
- TimeoutSec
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

### -Wait

Waits for the task to stop running and writes its results.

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

### System.Object

-Data takes it from the pipeline by value.

## OUTPUTS

### Community.NetBrain.TriggeredAutomation.NetBrainTafIncident

Represents the incident and task a TAF trigger made.

### Community.NetBrain.TriggeredAutomation.NetBrainTafResult

Represents a TAF task's state and its Network Intents' results. StartTime and the fields after it come from Get Trigger Result V2 only (R11.1b and later).

## NOTES

Supports -WhatIf and -Confirm.

Returns once NetBrain has accepted the work. -Wait follows it to the end, checking every -PollIntervalSec seconds for at most -TimeoutSec seconds.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
