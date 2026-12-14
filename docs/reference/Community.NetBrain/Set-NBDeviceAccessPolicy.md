---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Set-NBDeviceAccessPolicy.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Set-NBDeviceAccessPolicy
---

# Set-NBDeviceAccessPolicy

## SYNOPSIS

Changes a device access policy of the current domain.

## SYNTAX

### KeepScope (Default)

```
Set-NBDeviceAccessPolicy [-Name] <string> [-NewName <string>]
 [-Privilege <NetBrainDeviceAccessPrivilege[]>] [-Description <string>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### AllDevices

```
Set-NBDeviceAccessPolicy [-Name] <string> -AllDevices [-NewName <string>]
 [-Privilege <NetBrainDeviceAccessPrivilege[]>] [-Description <string>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### SiteId

```
Set-NBDeviceAccessPolicy [-Name] <string> -SiteId <string[]> [-NewName <string>]
 [-Privilege <NetBrainDeviceAccessPrivilege[]>] [-Description <string>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

### SitePath

```
Set-NBDeviceAccessPolicy [-Name] <string> -SitePath <NetBrainSitePath[]> [-NewName <string>]
 [-Privilege <NetBrainDeviceAccessPrivilege[]>] [-Description <string>]
 [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

NetBrain takes the whole policy on every change: what is not given is read from the server first and sent as it is. -SiteId, -SitePath or -AllDevices changes which devices it covers.

## EXAMPLES

### Example 1: Widen a policy to every device

```powershell
Set-NBDeviceAccessPolicy 'HQ read-only' -NewName 'All read-only' -AllDevices
```

## PARAMETERS

### -AllDevices

The policy covers every device from now on.

```yaml
Type: System.Management.Automation.SwitchParameter
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: AllDevices
  Position: Named
  IsRequired: true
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

### -Description

A new description.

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

### -Name

The policy name.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- PolicyName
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

### -NewName

A new name.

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

### -Privilege

What the policy allows from now on.

```yaml
Type: Community.NetBrain.Users.NetBrainDeviceAccessPrivilege[]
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

### -SiteId

The ids of the sites whose devices the policy covers from now on.

```yaml
Type: System.String[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: SiteId
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -SitePath

The paths of the sites whose devices the policy covers from now on.

```yaml
Type: Community.NetBrain.Sites.NetBrainSitePath[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: SitePath
  Position: Named
  IsRequired: true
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

-Name takes it from the pipeline by property name (Name, PolicyName).

## OUTPUTS

### System.Void

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Get-NBDeviceAccessPolicy](Get-NBDeviceAccessPolicy.md)
- [New-NBDeviceAccessPolicy](New-NBDeviceAccessPolicy.md)
- [Remove-NBDeviceAccessPolicy](Remove-NBDeviceAccessPolicy.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
