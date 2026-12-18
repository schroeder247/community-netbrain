<!-- This Source Code Form is subject to the terms of the Mozilla Public
License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0 -->
# Tutorial: an inventory report in .NET

In about 30 minutes you build a console tool that writes a CSV inventory of one NetBrain site, flags devices NetBrain
has not discovered for 30 days, stops cleanly on Ctrl+C, and reports NetBrain's refusals in one line. Nothing here
changes NetBrain.

**Before you start:** the package in a local source ([Install](../docs/start/install.md)), and the
[.NET quickstart](../docs/start/quickstart-dotnet.md) done. Every snippet on this page is compiled with the
repository's samples, so it builds as shown.

## 1. Create the project

```bash
dotnet new console --name InventoryReport
cd InventoryReport
dotnet add package Community.NetBrain.Sdk --prerelease
```

Create `Inventory.cs` with these usings and a class that holds the steps below:

```csharp
using System.Globalization;
using System.Text;
using Community.NetBrain;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;

internal static class Inventory
{
    // steps 2 to 5 go here
}
```

## 2. A row of the report

A record keeps each row immutable, and the rule for "stale" sits with the data it reads:

[!code-csharp[](../samples/NetBrain.Samples/InventoryReport.cs#row)]

## 3. Connect from the environment

Keep the server and the account out of the code, so one build runs against a lab and production alike:

[!code-csharp[](../samples/NetBrain.Samples/InventoryReport.cs#connect)]

On R12 and later, `WithClientSecret` (OAuth client credentials) signs in without a user's password and leaves no
NetBrain session behind. See [Sessions and sign-in](../docs/concepts/sessions.md).

## 4. Collect the devices

[!code-csharp[](../samples/NetBrain.Samples/InventoryReport.cs#collect)]

The lambda becomes NetBrain's own filter, so only the site's devices cross the network. The cancellation token stops
paging as soon as it fires. [LINQ and the server](../docs/advanced/dotnet/linq.md) lists what NetBrain can filter by.

## 5. Write the CSV

[!code-csharp[](../samples/NetBrain.Samples/InventoryReport.cs#write)]

## 6. Put it together

Make this the body of a `MainAsync(string[] args)` method in `Inventory`, and call it from `Program.cs` with
`return await Inventory.MainAsync(args);`:

[!code-csharp[](../samples/NetBrain.Samples/InventoryReport.cs#main)]

The exit code tells a scheduler what happened: 0 for success, 1 for a refusal, 2 for a cancellation.

## 7. Run it

```bash
export NETBRAIN_ENDPOINT=netbrain.example.com NETBRAIN_USER=api-reader NETBRAIN_TENANT='Initial Tenant' NETBRAIN_DOMAIN=Production
export NETBRAIN_PASSWORD='...'
dotnet run -- 'My Network/US/HQ'
```

## Where next

- Log each call with `UseLogging`: [Log and diagnose](../docs/guides/dotnet/logging.md).
- Run it inside a host with dependency injection and configuration: [In an application](../docs/learn/dotnet/05-in-an-application.md).
- Test it without a server: [Test code that uses the SDK](../docs/guides/dotnet/testing.md).
- More single jobs: [.NET recipes](Recipes-dotnet).
