<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Install

Community NetBrain is in alpha (0.1.0-alpha.1). It is not yet published to NuGet or the PowerShell Gallery, so you
build it from source. Building takes a few minutes and produces both the .NET package and the PowerShell module.

> [!IMPORTANT]
> This is alpha software, provided as is. Point it at a lab server or a lab domain first. See
> [licence, trademarks and warranty](../LEGAL.md).

## Requirements

| To | You need |
|---|---|
| Build from source | Git and the .NET 11 SDK (the version `global.json` names, or a later feature band) |
| Use the .NET SDK | An application that targets .NET 10 or .NET 11 |
| Use the PowerShell module | PowerShell 7.6 or later, on Windows, macOS or Linux |
| Connect | A NetBrain server from 7.1 to R13, and a NetBrain account; on R12 and later, a Token User token or OAuth client credentials also work |

## Get the source and build

```bash
git clone https://github.com/schroeder247/community-netbrain.git
cd community-netbrain
dotnet build NetBrain.slnx --configuration Release
```

## The PowerShell module

The build writes the module to `src/NetBrain.PowerShell/bin/Release/net10.0/`. Copy that folder to a folder on
your `PSModulePath` under the name `Community.NetBrain`, so `Import-Module` finds it by name:

```powershell
$modules = ($env:PSModulePath -split [IO.Path]::PathSeparator)[0]
Copy-Item ./src/NetBrain.PowerShell/bin/Release/net10.0 (Join-Path $modules 'Community.NetBrain') -Recurse
Import-Module Community.NetBrain
Get-Command -Module Community.NetBrain | Measure-Object
```

Or import it in place, without copying:

```powershell
Import-Module ./src/NetBrain.PowerShell/bin/Release/net10.0/Community.NetBrain.psd1
```

## The .NET package

Pack the SDK into a local folder and add that folder as a package source:

```bash
dotnet pack src/NetBrain.Sdk/NetBrain.Sdk.csproj --configuration Release --output ~/netbrain-packages
dotnet nuget add source ~/netbrain-packages --name community-netbrain-local
```

Then reference it from your project. It is a prerelease, so name the version or pass `--prerelease`:

```bash
dotnet add package Community.NetBrain.Sdk --prerelease
```

The package carries a build for .NET 10 and one for .NET 11; your application gets the one for its runtime.

## Check it works

The [PowerShell quickstart](quickstart-powershell.md) and the [.NET quickstart](quickstart-dotnet.md) each take about
five minutes and end with live data from your server.
