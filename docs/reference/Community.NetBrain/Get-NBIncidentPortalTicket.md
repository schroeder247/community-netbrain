---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBIncidentPortalTicket.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBIncidentPortalTicket
---

# Get-NBIncidentPortalTicket

## SYNOPSIS

Gets a temporary Incident Portal access token, which opens an incident's portal without signing in (R10.1 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBIncidentPortalTicket [-PortalId] <string> [-Scope <string>] [-TenantId <string>]
 [-DomainId <string>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Names the portal record by id, or takes an incident's IncidentId through the pipeline. The token is a credential: the object's Ticket holds it, and its text form leaves it out.

## EXAMPLES

### Example 1: Get a portal ticket for a new incident

Pipes the incident a trigger made; its IncidentId binds to -PortalId. The ticket is a secret: share it only with the person who should open the portal.

```powershell
Start-NBTriggeredDiagnosis -Data @{ host = 'core1'; message = 'BGP down' } | Get-NBIncidentPortalTicket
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

### -PortalId

The Incident Portal record's id, such as an incident id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- IncidentId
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

### System.String

-PortalId takes it from the pipeline by value or by property name (PortalId, IncidentId).

## OUTPUTS

### Community.NetBrain.TriggeredAutomation.NetBrainPortalTicket

A temporary Incident Portal access token: add it to a portal URL as `?token=` to open the incident without signing in. It is a credential: ToString leaves it out.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
