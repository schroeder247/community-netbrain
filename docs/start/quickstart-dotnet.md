<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Quickstart: .NET

In five minutes you create a console application that connects to NetBrain and lists devices. Nothing in this
quickstart changes your server.

> [!NOTE]
> Scripting in PowerShell instead? See the [PowerShell quickstart](quickstart-powershell.md).

## Before you start

- The .NET 10 or .NET 11 SDK, and the package in a local source as [Install](install.md) describes.
- A NetBrain server and an account that can read devices. A lab server is best.

## 1. Create the project

```bash
dotnet new console --name NetBrainQuickstart
cd NetBrainQuickstart
dotnet add package Community.NetBrain.Sdk --prerelease
```

## 2. Write the program

Replace `Program.cs` with these three lines:

```csharp
using Community.NetBrain;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
```

followed by this program, with the server, account, tenant and domain changed to yours:

[!code-csharp[](../../samples/NetBrain.Samples/Quickstart.cs#program)]

- `NetBrainClient` holds the connection settings and one NetBrain session. It signs in on first use and signs out when
  disposed, which `await using` does for you.
- `GetServiceAsync` answers the service for your server's **release family**. Its type tells you what that release
  can do: `NetBrainR12Service` and later have the newer endpoints.
- `EnumerateAsync` turns the lambda into NetBrain's own filter, and fetches pages only while you keep reading.

## 3. Run it

```bash
export NETBRAIN_PASSWORD='...'
dotnet run
```

On Windows PowerShell, set the variable with `$env:NETBRAIN_PASSWORD = '...'`.

## 4. Handle a refusal

When NetBrain refuses a call, the SDK throws one exception type, `NetBrainApiException`, whatever HTTP status NetBrain
used. Its `Kind` says why:

[!code-csharp[](../../samples/NetBrain.Samples/Quickstart.cs#refusal)]

## Next steps

- [Learn the .NET SDK](../learn/dotnet/index.md): five lessons, from a first client to a hosted application.
- [How-to guides](../guides/dotnet/index.md): logging, several releases, site transactions, testing.
- [API reference](../../api/index.md): every type and member.
- The [wiki](https://github.com/schroeder247/community-netbrain/wiki): learning paths, tutorials, recipes, the FAQ and [troubleshooting](https://github.com/schroeder247/community-netbrain/wiki/Troubleshooting).
