---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/New-NBNetworkSetting.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: New-NBNetworkSetting
---

# New-NBNetworkSetting

## SYNOPSIS

Adds a network setting: a Telnet/SSH login, privilege login, SNMP credential, jump box or SSH private key.

## SYNTAX

### __AllParameterSets

```
New-NBNetworkSetting [-Kind] <NetBrainNetworkSettingKind> [-Alias] <string>
 [-Credential <pscredential>] [-UserName <string>] [-CliMode <NetBrainCliLoginMode>]
 [-KeyName <string>] [-SnmpVersion <string>] [-ReadCommunity <securestring>]
 [-V3Credential <pscredential>] [-V3AuthMode <NetBrainSnmpV3AuthMode>]
 [-V3AuthProtocol <NetBrainSnmpV3AuthProtocol>] [-V3EncryptProtocol <NetBrainSnmpV3EncryptProtocol>]
 [-V3EncryptPassword <securestring>] [-V3ContextName <string>] [-IpAddress <ipaddress>]
 [-AccessMode <NetBrainCliAccessMode>] [-Port <int>] [-Prompt <IDictionary>]
 [-TelnetCommand <string>] [-SshCommand <string>] [-QuitCommand <string>]
 [-KeyContent <securestring>] [-KeyPath <string>] [-Md5KeyContent <string>]
 [-Passphrase <securestring>] [-Connection <NetBrainConnection>] [-WhatIf] [-Confirm]
 [<CommonParameters>]
```

## ALIASES

This cmdlet has no aliases.

## DESCRIPTION

-Kind and -Alias name it; the other parameters each belong to some kinds, and one given for another kind is refused. Passwords come as PSCredentials (Get-Credential), community strings and keys as SecureStrings, or a key from -KeyPath.

## EXAMPLES

### Example 1: Add a Telnet/SSH login

```powershell
New-NBNetworkSetting TelnetLogin netops-ssh -Credential (Get-Credential)
```

### Example 2: Add an SNMP v2c community

```powershell
New-NBNetworkSetting Snmp campus-ro -SnmpVersion 1 -ReadCommunity (Read-Host 'Community' -AsSecureString)
```

### Example 3: Add an SNMPv3 credential

```powershell
New-NBNetworkSetting Snmp campus-v3 -SnmpVersion 3 -V3Credential (Get-Credential snmpuser) -V3AuthMode AuthPriv `
    -V3AuthProtocol Sha -V3EncryptProtocol Aes -V3EncryptPassword (Read-Host 'Privacy password' -AsSecureString)
```

## PARAMETERS

### -AccessMode

The protocol from the front server to the jump box: Telnet, Ssh or SshPublicKey (JumpBox).

```yaml
Type: System.Nullable`1[Community.NetBrain.DeviceSettings.NetBrainCliAccessMode]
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

### -Alias

The setting's alias, which names it.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Name
ParameterSets:
- Name: (All)
  Position: 1
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: true
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -CliMode

How a Telnet/SSH login authenticates: Password or PublicKey (TelnetLogin).

```yaml
Type: System.Nullable`1[Community.NetBrain.NetworkSettings.NetBrainCliLoginMode]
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

### -Credential

The user name and password (TelnetLogin, PrivilegeLogin, JumpBox).

```yaml
Type: System.Management.Automation.PSCredential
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

### -IpAddress

The jump box's IP address (JumpBox).

```yaml
Type: System.Net.IPAddress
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

### -KeyContent

The key's content (PrivateKey); or -KeyPath.

```yaml
Type: System.Security.SecureString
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

### -KeyName

The SSH key's name (TelnetLogin and JumpBox with a public key; PrivateKey's file name).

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

### -KeyPath

A file to read the key's content from (PrivateKey).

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

The kind: TelnetLogin, PrivilegeLogin, Snmp, JumpBox or PrivateKey.

```yaml
Type: Community.NetBrain.NetworkSettings.NetBrainNetworkSettingKind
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

### -Md5KeyContent

The MD5 digest of the key's content (PrivateKey).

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

### -Passphrase

The key's passphrase (PrivateKey).

```yaml
Type: System.Security.SecureString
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

### -Port

The jump box's port (JumpBox).

```yaml
Type: System.Nullable`1[System.Int32]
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

### -Prompt

The jump box's prompts by name: Login, Password, Command and YesNo (JumpBox).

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

### -QuitCommand

The command that leaves the jump box (JumpBox).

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

### -ReadCommunity

The read community string, v1 and v2c (Snmp).

```yaml
Type: System.Security.SecureString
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

### -SnmpVersion

The SNMP version: 1 for v1 and v2c, 3 for v3 (Snmp).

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

### -SshCommand

The command that reaches a device by SSH, such as 'ssh -l $(USERNAME) -p $(PORT) $(IP)' (JumpBox).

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

### -TelnetCommand

The command that reaches a device by Telnet, such as 'telnet $(IP) $(PORT)' (JumpBox).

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

### -UserName

The user name alone, its password left as it is (TelnetLogin, PrivilegeLogin, JumpBox).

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

### -V3AuthMode

The SNMPv3 security level: NoAuthNoPriv, AuthNoPriv or AuthPriv (Snmp).

```yaml
Type: System.Nullable`1[Community.NetBrain.NetworkSettings.NetBrainSnmpV3AuthMode]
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

### -V3AuthProtocol

The SNMPv3 authentication protocol: Md5 or Sha (Snmp).

```yaml
Type: System.Nullable`1[Community.NetBrain.NetworkSettings.NetBrainSnmpV3AuthProtocol]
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

### -V3ContextName

The SNMPv3 context name (Snmp).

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

### -V3Credential

The SNMPv3 user name and authentication password (Snmp).

```yaml
Type: System.Management.Automation.PSCredential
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

### -V3EncryptPassword

The SNMPv3 privacy password (Snmp).

```yaml
Type: System.Security.SecureString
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

### -V3EncryptProtocol

The SNMPv3 privacy protocol: Des, Aes, Aes192 or Aes256 (Snmp).

```yaml
Type: System.Nullable`1[Community.NetBrain.NetworkSettings.NetBrainSnmpV3EncryptProtocol]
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

### Community.NetBrain.NetworkSettings.NetBrainNetworkSettingKind

-Kind takes it from the pipeline by property name (Kind).

### System.String

-Alias takes it from the pipeline by property name (Alias, Name).

## OUTPUTS

### System.Void

## NOTES

Supports -WhatIf and -Confirm.

Takes secrets only as a PSCredential or SecureString, and never writes them to output or logs.

## RELATED LINKS

- [Get-NBNetworkSetting](Get-NBNetworkSetting.md)
- [Remove-NBNetworkSetting](Remove-NBNetworkSetting.md)
- [Set-NBNetworkSetting](Set-NBNetworkSetting.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
