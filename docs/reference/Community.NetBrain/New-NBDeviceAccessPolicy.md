---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/New-NBDeviceAccessPolicy.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: New-NBDeviceAccessPolicy
---

# New-NBDeviceAccessPolicy

## SYNOPSIS

Creates a device access policy in the current domain.

## SYNTAX

### AllDevices (Default)

```
New-NBDeviceAccessPolicy [-Name] <string> [-Privilege] <NetBrainDeviceAccessPrivilege[]>
 [-Description <string>] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm]
 [<CommonParameters>]
```

### SiteId

```
New-NBDeviceAccessPolicy [-Name] <string> [-Privilege] <NetBrainDeviceAccessPrivilege[]>
 -SiteId <string[]> [-Description <string>] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm]
 [<CommonParameters>]
```

### SitePath

```
New-NBDeviceAccessPolicy [-Name] <string> [-Privilege] <NetBrainDeviceAccessPrivilege[]>
 -SitePath <NetBrainSitePath[]> [-Description <string>] [-Connection <NetBrainConnection>] [-WhatIf]
 [-Confirm] [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

The policy covers every device unless -SiteId or -SitePath names its sites.

## EXAMPLES

### Example 1: Create a read-only policy for a site

```powershell
New-NBDeviceAccessPolicy 'HQ read-only' ViewData -SitePath 'My Network/US/HQ' -Description 'NOC staff'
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

### -Description

The description.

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
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Privilege

What the policy allows on its devices: ViewData, ExecuteNetworkChange or both.

```yaml
Type: Community.NetBrain.Users.NetBrainDeviceAccessPrivilege[]
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: (All)
  Position: 1
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -SiteId

The ids of the sites whose devices the policy covers.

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

The paths of the sites whose devices the policy covers, such as 'My Network/Boston'.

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

## OUTPUTS

### System.Void

## NOTES

Supports -WhatIf and -Confirm.

## RELATED LINKS

- [Get-NBDeviceAccessPolicy](Get-NBDeviceAccessPolicy.md)
- [Remove-NBDeviceAccessPolicy](Remove-NBDeviceAccessPolicy.md)
- [Set-NBDeviceAccessPolicy](Set-NBDeviceAccessPolicy.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
