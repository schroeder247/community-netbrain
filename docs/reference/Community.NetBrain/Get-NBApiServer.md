---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBApiServer.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBApiServer
---

# Get-NBApiServer

## SYNOPSIS

Gets the API servers configured in the domain: the third-party services NetBrain reads devices from, such as ServiceNow, AWS or Azure (R10.0a and later).

## SYNTAX

### __AllParameterSets

```
Get-NBApiServer [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

Lists every API server of the current domain with its type, endpoint, user name and front server; its password is never read or written. Set-NBApiServerCredential changes an API server's sign-in, and the AWS and Azure commands manage those accounts.

## EXAMPLES

### Example 1: List the domain's API servers

```powershell
Get-NBApiServer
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

## OUTPUTS

### Community.NetBrain.ApiServers.NetBrainApiServer

Represents an API server configured in the domain: a third-party service NetBrain reads devices from, such as ServiceNow, AWS or Azure.

## NOTES

## RELATED LINKS

- [about_Community.NetBrain](../about_Community.NetBrain.md)
