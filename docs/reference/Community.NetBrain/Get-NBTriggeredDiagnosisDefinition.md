---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBTriggeredDiagnosisDefinition.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBTriggeredDiagnosisDefinition
---

# Get-NBTriggeredDiagnosisDefinition

## SYNOPSIS

Gets the Triggered Diagnosis definitions that can be triggered by hand, with the parameters each takes (TAF, R10.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBTriggeredDiagnosisDefinition [-Kind] <NetBrainTafManualKind> [-Scope <string>]
 [-TenantId <string>] [-DomainId <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Kind Map lists definitions that trigger a map; Diagnosis, those that trigger a diagnosis task. Pass a definition's Id to Start-NBTriggeredDiagnosis -DiagnosisId.

## EXAMPLES

### Example 1: List the diagnoses you can trigger by hand

```powershell
Get-NBTriggeredDiagnosisDefinition Diagnosis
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

### -Kind

Map or Diagnosis.

```yaml
Type: Community.NetBrain.TriggeredAutomation.NetBrainTafManualKind
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 0
  IsRequired: true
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### Community.NetBrain.TriggeredAutomation.NetBrainTafDiagnosis

Represents a Triggered Diagnosis definition that can be triggered by hand.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
