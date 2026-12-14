// This Source Code Form is subject to the terms of the Mozilla Public
// License, v. 2.0. Copyright (c) 2026 Community NetBrain contributors. SPDX-License-Identifier: MPL-2.0
using System.Text.Json;
using Community.NetBrain.Devices;
using Community.NetBrain.Services;
using Community.NetBrain.Sites;

namespace Community.NetBrain.Samples;

/// <summary>Lesson 2: reading devices and sites, and what the records carry.</summary>
internal static class ReadingData
{
    internal static async Task FilterAsync(NetBrainService netbrain)
    {
        #region filter
        // The predicate becomes NetBrain's own filter: nothing is fetched to be thrown away.
        NetBrainSitePath hq = new("My Network/US/HQ");
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(d => d.Vendor == "Cisco" && d.Site == hq))
        {
            Console.WriteLine($"{device.Hostname} {device.ManagementIp}");
        }
        #endregion
    }

    internal static async Task QueryAsync(NetBrainService netbrain)
    {
        #region query
        NetBrainDeviceQuery query = new NetBrainDeviceQuery()
            .WithHostname("core1", "core2")
            .WithAttribute("model", "ISR4451");

        int seen = 0;
        await foreach (NetBrainDevice device in netbrain.Devices.EnumerateAsync(query))
        {
            // Pages are read as you go: stopping early stops the paging.
            if (++seen > 10) break;
            Console.WriteLine(device.Hostname);
        }
        #endregion
    }

    internal static async Task SitesAsync(NetBrainService netbrain)
    {
        #region sites
        NetBrainSite hq = await netbrain.Sites.GetAsync(NetBrainSiteSelector.ByPath("My Network/US/HQ"));
        IReadOnlyList<NetBrainDevice> devices = await netbrain.Sites.GetDevicesAsync(NetBrainSiteSelector.ById(hq.Id));
        Console.WriteLine($"{hq.Path}: {devices.Count} devices");
        #endregion
    }

    internal static void Extra(NetBrainDevice device)
    {
        #region extra
        // Common attributes are properties; every other attribute, customized ones included, is kept as NetBrain sent it.
        Console.WriteLine($"{device.Hostname}: {device.Vendor} {device.Model}, serial {device.SerialNumber}");
        if (device.Attributes.TryGetValue("rackPosition", out JsonElement rack))
        {
            Console.WriteLine(rack.ToString());
        }
        #endregion
    }
}
