---
document type: cmdlet
external help file: Community.NetBrain.PowerShell.dll-Help.xml
HelpUri: https://github.com/schroeder247/community-netbrain/blob/main/docs/reference/Community.NetBrain/Connect-NBServer.md
Locale: en-US
Module Name: Community.NetBrain
PlatyPS schema version: 2024-05-01
title: Connect-NBServer
---

# Connect-NBServer

## SYNOPSIS

Connects to a NetBrain server and makes it the current connection.

## SYNTAX

### Login (Default)

```
Connect-NBServer [-Server] <string> -Credential <pscredential> [-AuthenticationServer <string>]
 [-Tenant <string>] [-Domain <string>] [-ServiceVersion <NetBrainServiceVersion>] [-Name <string>]
 [-Port <int>] [-Scheme <string>] [-SessionPerCommand] [-SkipCertificateCheck]
 [-AllowUnencryptedCredential] [-NoDefault] [<CommonParameters>]
```

### TokenUser

```
Connect-NBServer [-Server] <string> -TokenUser <securestring> [-Tenant <string>] [-Domain <string>]
 [-ServiceVersion <NetBrainServiceVersion>] [-Name <string>] [-Port <int>] [-Scheme <string>]
 [-SessionPerCommand] [-SkipCertificateCheck] [-AllowUnencryptedCredential] [-NoDefault]
 [<CommonParameters>]
```

### ClientCredential

```
Connect-NBServer [-Server] <string> -ClientCredential <pscredential> [-Tenant <string>]
 [-Domain <string>] [-ServiceVersion <NetBrainServiceVersion>] [-Name <string>] [-Port <int>]
 [-Scheme <string>] [-SessionPerCommand] [-SkipCertificateCheck] [-AllowUnencryptedCredential]
 [-NoDefault] [<CommonParameters>]
```

## ALIASES

- New-NBSession

## DESCRIPTION

Signs in (a user login, a Token User token or OAuth client credentials), works out the server's release family and keeps the connection for later commands. The connection signs out on Disconnect-NBServer, Remove-Module and when PowerShell exits; with -SessionPerCommand each command signs in and out itself, so no session outlives a command.

## EXAMPLES

### Example 1: Connect with a user and password

Signs in, works in a tenant and domain, and makes the connection current for later commands.

```powershell
Connect-NBServer netbrain.example.com -Credential (Get-Credential) -Tenant 'Initial Tenant' -Domain Production
```

### Example 2: Connect a scheduled job with OAuth client credentials

On R12 and later, client credentials sign in without a password and leave no NetBrain session behind. The client id is the user name and the secret the password. Export-Clixml encrypts the saved credential only on Windows; on Linux and macOS keep it in a vault, such as Microsoft.PowerShell.SecretManagement's Get-Secret.

```powershell
$client = Import-Clixml ./netbrain-client.xml   # a PSCredential saved with Export-Clixml on Windows
Connect-NBServer netbrain.example.com -ClientCredential $client -Tenant 'Initial Tenant' -Domain Production
```

### Example 3: Keep two connections

Names each connection; commands use the current one unless -Connection names another.

```powershell
$credential = Get-Credential
Connect-NBServer nb-prod.example.com -Credential $credential -Name prod
Connect-NBServer nb-lab.example.com -Credential $credential -Name lab -NoDefault
Get-NBDevice -Connection lab | Select-Object -First 5
```

## PARAMETERS

### -AllowUnencryptedCredential

Allows the credential over plain http to another machine.

```yaml
Type: System.Management.Automation.SwitchParameter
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

### -AuthenticationServer

The external authentication server (LDAP, AD or TACACS+) an external user belongs to.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Login
  Position: Named
  IsRequired: false
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -CertValidation

The older spelling of -SkipCertificateCheck: -CertValidation $false.

```yaml
Type: System.Boolean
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

### -ClientCredential

OAuth 2.0 client credentials (R12 and later): the client id as the user name and the secret as the password. No server session is left behind.

```yaml
Type: System.Management.Automation.PSCredential
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: ClientCredential
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Credential

The NetBrain user and password.

```yaml
Type: System.Management.Automation.PSCredential
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: Login
  Position: Named
  IsRequired: true
  ValueFromPipeline: false
  ValueFromPipelineByPropertyName: false
  ValueFromRemainingArguments: false
DontShow: false
AcceptedValues: []
HelpMessage: ''
```

### -Default

Accepted for scripts written for New-NBSession; a new connection is current unless -NoDefault.

```yaml
Type: System.Management.Automation.SwitchParameter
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

### -Domain

The domain to work in, by name or id.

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

The connection's name; the server's host name when left out.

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

### -NoDefault

Keeps the current connection current.

```yaml
Type: System.Management.Automation.SwitchParameter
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

The port, when not in -Server.

```yaml
Type: System.Int32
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

### -Scheme

The scheme, when not in -Server.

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

### -Server

The server: a host name (https is assumed) or an address such as https://netbrain.example.com:8443.

```yaml
Type: System.String
DefaultValue: ''
SupportsWildcards: false
Aliases:
- Host
- Uri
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

### -ServiceVersion

The release family, when it should not be asked of the server.

```yaml
Type: System.Nullable`1[Community.NetBrain.NetBrainServiceVersion]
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

### -SessionPerCommand

Each command signs in at its start and out at its end: no NetBrain session outlives a command, at the cost of a sign-in per command.

```yaml
Type: System.Management.Automation.SwitchParameter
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

### -SkipCertificateCheck

Accepts the server's certificate without validating it (a lab server only).

```yaml
Type: System.Management.Automation.SwitchParameter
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

### -Tenant

The tenant to work in, by name or id.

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

### -TokenUser

A Token User token (R12 and later).

```yaml
Type: System.Security.SecureString
DefaultValue: ''
SupportsWildcards: false
Aliases: []
ParameterSets:
- Name: TokenUser
  Position: Named
  IsRequired: true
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

### Community.NetBrain.PowerShell.NetBrainConnection

Represents a connection `Connect-NBServer` made: one NetBrain server, its client and the service of its release family. Commands take it with `-Connection` (alias `-Session`) or use the current one.

## NOTES

Takes secrets only as a PSCredential or SecureString, and never writes them to output or logs.

## RELATED LINKS

- [Disconnect-NBServer](Disconnect-NBServer.md)
- [about_Community.NetBrain](../about_Community.NetBrain.md)
