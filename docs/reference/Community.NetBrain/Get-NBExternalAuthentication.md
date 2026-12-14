---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBExternalAuthentication.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBExternalAuthentication
---

# Get-NBExternalAuthentication

## SYNOPSIS

Gets an external authentication configuration: an AD or LDAP server, its groups and mappings (R12.3 and later).

## SYNTAX

### __AllParameterSets

```
Get-NBExternalAuthentication [-Name] <string> [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

NetBrain answers one configuration by its alias and has no call that lists them. Its documented path is misspelled (ExternalAuthtication); the command sends that path and, if the server does not serve it, the corrected one.

## EXAMPLES

### Example 1: Get an AD configuration

```powershell
Get-NBExternalAuthentication CorpAD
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

### -Name

The configuration's alias.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Alias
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

### CommonParameters

This cmdlet supports the common parameters: -Debug, -ErrorAction, -ErrorVariable,
-InformationAction, -InformationVariable, -OutBuffer, -OutVariable, -PipelineVariable,
-ProgressAction, -Verbose, -WarningAction, and -WarningVariable. For more information, see
[about_CommonParameters](https://go.microsoft.com/fwlink/?LinkID=113216).

## INPUTS

### System.String

-Name takes it from the pipeline by property name (Name, Alias).

## OUTPUTS

### Community.NetBrain.Users.NetBrainExternalAuthentication

Represents an external authentication configuration (R12.3 and later): an AD or LDAP server NetBrain signs users in against, named by its alias. Read one with GetAsync, change it with `with` and save it with SaveAsync.

## NOTES

On a release older than the one its synopsis names, it stops with a NetBrainRefused.NotSupported error before sending anything.

## RELATED LINKS

- [New-NBExternalAuthentication](New-NBExternalAuthentication.md)
- [Remove-NBExternalAuthentication](Remove-NBExternalAuthentication.md)
- [Set-NBExternalAuthentication](Set-NBExternalAuthentication.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
