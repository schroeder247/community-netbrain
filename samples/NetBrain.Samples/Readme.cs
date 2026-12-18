// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Devices;
using Community.NetBrain.Services;

namespace Community.NetBrain.Samples;

/// <summary>The README's example, compiled; a test checks that the README shows this region as it is.</summary>
internal static class Readme
{
    internal static async Task OverviewAsync(string userName, string password)
    {
        #region readme
        await using NetBrainClient client = NetBrainClient.CreateBuilder()
            .WithEndpoint("netbrain.example.com")
            .WithLogin(userName, password)
            .WithDomain("Initial Tenant", "Production")
            .Build();

        // Asks the server which release it runs and answers that release's service.
        NetBrainService netbrain = await client.GetServiceAsync();

        // NetBrain filters; pages are fetched only as the loop reads them.
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco"))
            Console.WriteLine($"{device.Hostname} {device.ManagementIp}");
        #endregion
    }
}
