---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Get-NBAwsAccount.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Get-NBAwsAccount
---

# Get-NBAwsAccount

## SYNOPSIS

Gets AWS accounts in API Server Manager, all or by id, AWS account id or name (R10.0a and later).

## SYNTAX

### List (Default)

```
Get-NBAwsAccount [-AccountId <string>] [-Name <string>] [-Connection <NetBrainConnection>]
 [<CommonParameters>]
```

### ById

```
Get-NBAwsAccount [-Id] <string> [-Connection <NetBrainConnection>] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

NetBrain never answers an account's secret access key.

## EXAMPLES

### Example 1: List the AWS accounts

```powershell
Get-NBAwsAccount
```

### Example 2: Get an account by its AWS account number

```powershell
Get-NBAwsAccount -AccountId 123456789012
```

## PARAMETERS

### -AccountId

Only the account with this AWS account id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: List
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

### -Id

The API server's id.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ById
  Position: 0
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Name

Only the account with this name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: List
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

-Id takes it from the pipeline by property name (Id).

## OUTPUTS

### Community.NetBrain.ApiServers.NetBrainAwsAccount

Represents an AWS account in API Server Manager; NetBrain never answers its secret access key.

## NOTES

## RELATED LINKS

- [New-NBAwsAccount](New-NBAwsAccount.md)
- [Remove-NBAwsAccount](Remove-NBAwsAccount.md)
- [Set-NBAwsAccount](Set-NBAwsAccount.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
