// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Devices;
using Community.NetBrain.Services;

namespace Community.NetBrain.Samples;

/// <summary>The .NET quickstart (docs/quickstart/dotnet.md): a first program, start to finish.</summary>
internal static class Quickstart
{
    internal static async Task RunAsync()
    {
        #region program
        // Program.cs: read the password from the environment, never from source.
        string password = Environment.GetEnvironmentVariable("NETBRAIN_PASSWORD")
            ?? throw new InvalidOperationException("Set NETBRAIN_PASSWORD first.");

        await using NetBrainClient client = NetBrainClient.CreateBuilder()
            .WithEndpoint("netbrain.example.com")
            .WithLogin("api-reader", password)
            .WithDomain("Initial Tenant", "Production")
            .Build();

        // Signs in, asks the server which release it runs, and answers that release family's service.
        NetBrainService netbrain = await client.GetServiceAsync();
        NetBrainProductVersion version = await netbrain.GetProductVersionAsync();
        Console.WriteLine($"Connected to NetBrain {version.ProductVersion}");

        // NetBrain evaluates the filter; pages are fetched only as the loop asks for them.
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco"))
        {
            Console.WriteLine($"{device.Hostname,-24} {device.ManagementIp,-16} {device.Model}");
        }
        #endregion
    }

    internal static async Task RefusalAsync(NetBrainService netbrain)
    {
        #region refusal
        try
        {
            // A lookup by name answers null when nothing matches.
            NetBrainDevice? core = await netbrain.Devices.GetAsync("core1");
            Console.WriteLine(core is null ? "No device named core1." : $"{core.Hostname}: {core.Vendor} {core.Model}, site {core.Site}");
        }
        catch (NetBrainApiException refusal)
        {
            // Every refusal is this one exception, with NetBrain's status code and a Kind to branch on.
            Console.WriteLine($"NetBrain refused: {refusal.Kind} ({refusal.StatusCode} {refusal.StatusDescription})");
        }
        #endregion
    }
}
