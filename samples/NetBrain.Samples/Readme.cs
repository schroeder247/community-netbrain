// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. If a copy of the MPL was not distributed with this
// file, You can obtain one at https://mozilla.org/MPL/2.0/.
// SPDX-FileCopyrightText: 2026 Community NetBrain contributors
// SPDX-License-Identifier: MPL-2.0
using Community.NetBrain.Devices;
using Community.NetBrain.Discovery;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;
using Microsoft.Extensions.Logging;

namespace Community.NetBrain.Samples;

/// <summary>The README's example, compiled; a test checks that the README shows this region as it is.</summary>
internal static class Readme
{
    internal static async Task OverviewAsync(string userName, string password, ILoggerFactory loggerFactory)
    {
        #region readme
        await using NetBrainClient client = NetBrainClient.CreateBuilder()
            .WithEndpoint("netbrain.example.com")
            .WithLogin(userName, password)
            .WithDomain("Initial Tenant", "Production")
            .UseLogging(loggerFactory)
            .Build();

        NetBrainService netbrain = await client.GetServiceAsync();

        // NetBrain filters; nothing is fetched to be thrown away. Paging stops when you stop reading.
        NetBrainSitePath hq = new("My Network/HQ");
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco" && d.Site == hq))
            Console.WriteLine($"{device.Hostname} {device.ManagementIp}");

        // Wait for the run you started.
        IReadOnlyList<NetBrainDiscoveryResult> found = await netbrain.Discovery.RunAndWaitAsync("Nightly core");

        // R12 and later only, checked by type.
        NetBrainR12Service r12 = await client.GetServiceAsync<NetBrainR12Service>();
        var neighbors = await r12.Topology.GetNeighborsAsync(["core1"]);
        #endregion
        _ = (found, neighbors);
    }
}
