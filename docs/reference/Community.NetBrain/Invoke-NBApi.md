---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Invoke-NBApi.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Invoke-NBApi
---

# Invoke-NBApi

## SYNOPSIS

Calls any NetBrain endpoint and writes the reply as objects.

## SYNTAX

### __AllParameterSets

```
Invoke-NBApi [-Path] <string> [[-Method] <HttpMethod>] [-Query <hashtable>] [-Body <Object>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

The way to every endpoint the module has no command for yet (Get-NBApiEndpoint lists them). The call is checked against the endpoint catalog and refused when the server's release family does not document it; NetBrain's status code is checked on the reply.

## EXAMPLES

### Example 1: Call an endpoint the module has no command for

The call is checked against the endpoint catalog first, and NetBrain's status code on the reply.

```powershell
Invoke-NBApi /V1/CMDB/Sites/ChildSites -Query @{ sitePath = 'My Network' }
```

### Example 2: Send a body

A hashtable body is sent as JSON.

```powershell
Invoke-NBApi /V1/CMDB/Devices/Attributes -Method PUT -Body @{ hostname = 'core1'; attributeName = 'contact'; attributeValue = 'NOC' }
```

## PARAMETERS

### -Body

The body: a hashtable, an object or JSON text.

```yaml
Type: System.Object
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

### -Method

The HTTP method: GET, POST, PUT, DELETE or PATCH.

```yaml
Type: System.Net.Http.HttpMethod
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 1
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Path

The path under /ServicesAPI/API, such as /V1/CMDB/Sites/ChildSites.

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

### -Query

Query parameters; an array value repeats the parameter.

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

-Path takes it from the pipeline by property name (Path).

### System.Net.Http.HttpMethod

-Method takes it from the pipeline by property name (Method).

## OUTPUTS

### System.Management.Automation.PSObject

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
