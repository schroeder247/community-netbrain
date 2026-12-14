---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBUserUsageReport.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBUserUsageReport
---

# Get-NBUserUsageReport

## SYNOPSIS

Gets how NetBrain's users used it: a line per user, or with -UserName a line per session of one user.

## SYNTAX

### Summary (Default)

```
Get-NBUserUsageReport [-TenantId <string>] [-DomainId <string>] [-Since <datetime>]
 [-Until <datetime>] [-Connection <NetBrainConnection>] [<CommonParameters>]
```

### Detail

```
Get-NBUserUsageReport [-UserName] <string> [-AuthenticationServer <string>] [-TenantId <string>]
 [-DomainId <string>] [-Since <datetime>] [-Until <datetime>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Every tenant, domain and time unless narrowed. NetBrain writes the times in US form without a zone, which are read as UTC, and the durations as 9h 40m 34s, which are read as TimeSpan values.

## EXAMPLES

### Example 1: See who used NetBrain this month

```powershell
Get-NBUserUsageReport -Since (Get-Date -Day 1).Date
```

### Example 2: List one user's sessions

```powershell
Get-NBUserUsageReport alice -Since (Get-Date).AddDays(-7)
```

## PARAMETERS

### -AuthenticationServer

The user's authentication server, when two servers have the name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Detail
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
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

### -DomainId

Only this domain, by id.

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

### -Since

The start of the period.

```yaml
Type: System.Nullable`1[System.DateTime]
DefaultValue: ''
SupportsWildcards: false
Aliases:
- From
- StartTime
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

Only this tenant, by id.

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

### -Until

The end of the period.

```yaml
Type: System.Nullable`1[System.DateTime]
DefaultValue: ''
SupportsWildcards: false
Aliases:
- To
- EndTime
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

### -UserName

One user, whose sessions are listed one by one.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Name
ParameterSets:
- Name: Detail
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

-UserName takes it from the pipeline by property name (UserName, Name). -AuthenticationServer takes it from the pipeline by property name (AuthenticationServer).

## OUTPUTS

### Community.NetBrain.Users.NetBrainUserUsage

Represents one user's line of the usage summary (`GET /V1/CMDB/Users/UsageReport`).

### Community.NetBrain.Users.NetBrainUserSession

Represents one sign-in of a user, a line of the detail usage report (`GET /V1/CMDB/Users/DetailUsageReport`).

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
