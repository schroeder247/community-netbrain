<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# 1. Connect and look around

In this lesson you sign in to NetBrain, find out which release it runs, find commands and read their help, and move
between tenants and domains.

> [!NOTE]
> Writing C# instead? The same lesson for the SDK is [1. A first client](../dotnet/01-first-client.md).
> The ideas behind this lesson: [Release families](../../concepts/release-families.md), [Sessions and sign-in](../../concepts/sessions.md).

## Import the module and sign in

```powershell
Import-Module ./Community.NetBrain/Community.NetBrain.psd1
Connect-NBServer netbrain.example.com -Credential (Get-Credential) -Tenant 'Initial Tenant' -Domain Production
```

`Connect-NBServer` signs in, asks the server which NetBrain release it runs, and keeps the connection as the
*current* one: every later command uses it without being told. The connection keeps one NetBrain session for all
your commands and signs out when you run `Disconnect-NBServer`, remove the module or close PowerShell.

An account from Active Directory, LDAP or TACACS+ names its server with `-AuthenticationServer`. A lab server with a
self-signed certificate needs `-SkipCertificateCheck`; never use it in production.

## What did you connect to?

```powershell
Get-NBConnection -Current
Get-NBProductVersion
```

`Get-NBConnection` shows the server, the account and the **release family**: `V8` (7.1 to R10.0a), `R11`
(R10.1 to R11.1b), `R12` (R12 to R12.3a) or `R13`. NetBrain changed its API once, at R10.1, and only added to it
since; the family decides which form of each call the module sends. A command your release lacks stops with an
error that names the release it needs, and every command's synopsis says when it arrived, such as "(R12.3 and later)".

## Find commands and read their help

Every command is `Verb-NBNoun`. List them by noun, then read one's help:

```powershell
Get-Command -Module Community.NetBrain -Noun NBDevice*
Get-Help Get-NBDevice -Examples
Get-Help about_Community.NetBrain
```

`Get-Help` shows a synopsis, a description, every parameter and examples. `Get-Help Get-NBDevice -Online`
opens the same page in a browser. The topic `about_Community.NetBrain` explains the ideas this path builds on.

## Tenants and domains

NetBrain keeps devices in domains, and domains in tenants. List what you can reach, then move:

```powershell
Get-NBTenant
Get-NBDomain -Tenant 'Initial Tenant'
Set-NBDomain -Tenant 'Initial Tenant' -Domain Lab
```

`Set-NBDomain` changes the working domain of the current connection; later commands read and change that domain.

## Sign out

```powershell
Disconnect-NBServer
```

## Exercises

1. Connect to your lab server and note its release family and product version.
2. List the commands for discovery (`-Noun NBDiscovery*`) and read the examples of one of them.
3. List the domains of every tenant you can reach in one line. (Hint: pipe `Get-NBTenant`.)
4. Move to another domain, then back.

## Check yourself

<details><summary>Why can one command send different calls to two servers?</summary>

The module asks each server its release and sends that release family's form of the call. NetBrain changed the API at
R10.1, so an 8.x server and an R12 server can need different paths or bodies for the same task.
</details>

<details><summary>What happens to your NetBrain session when you close PowerShell?</summary>

The module signs out when PowerShell exits, as it does on `Disconnect-NBServer` and `Remove-Module`. Only a
process that is killed leaves its session to NetBrain's idle timeout.
</details>

<details><summary>Exercise 3: what is one way to list every tenant's domains?</summary>

`Get-NBTenant | Get-NBDomain`: each tenant's id binds to `Get-NBDomain -Tenant` through the pipeline.
</details>

Next: [2. Find and read](02-find-and-read.md).
